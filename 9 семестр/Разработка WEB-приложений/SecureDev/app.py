import secrets
from datetime import datetime, timedelta, timezone
from pathlib import Path

from flask import Flask, g, redirect, render_template, request, session
from werkzeug.security import check_password_hash, generate_password_hash

from database import get_db
from models import Session as DbSession, User
from services.calculations import calculate_tg, compare_modes

app = Flask(__name__)
app.secret_key = 'dev-secret-change-me'

LOG_PATH = Path(__file__).resolve().parent / "static" / "calc_log.txt"

# Маршруты, доступные без входа.
PUBLIC_ROUTES = {'/', '/login', '/register'}
SESSION_LIFETIME = timedelta(hours=1)


@app.before_request
def auth_middleware():
    """Пропускает к закрытым маршрутам только вошедших пользователей и удаляет старые сессии."""
    now = datetime.now(timezone.utc).replace(tzinfo=None)
    cutoff = now - SESSION_LIFETIME

    with get_db() as db:
        # Задание 3: автоматическое удаление просроченных сессий (старше 1 часа)
        db.query(DbSession).filter(DbSession.created_at < cutoff).delete()
        db.commit()

        sid = session.get('session_id')
        db_session = db.query(DbSession).filter_by(session_id=sid).first() if sid else None

        if sid and not db_session:
            session.clear()

        user = db.query(User).filter_by(id=db_session.user_id).first() if db_session else None

    # 1. Публичные страницы и статика (CSS) — пропускаем.
    if request.path in PUBLIC_ROUTES or request.path.startswith('/static/'):
        if user:
            g.current_user = {'id': user.id, 'username': user.username}
        return None

    # 2. Пользователь не вошёл — отправляем на страницу входа.
    if user is None:
        return redirect('/login')

    # 3. Пользователь вошёл — сохраняем его данные на время запроса.
    g.current_user = {'id': user.id, 'username': user.username}
    return None


@app.route('/')
def index():
    return render_template('index.html')


@app.route('/register', methods=['GET', 'POST'])
def register():
    if request.method == 'GET':
        return render_template('register.html')

    username = request.form['username'].strip()
    email = request.form['email'].strip()
    password = request.form['password']
    password_confirm = request.form['password_confirm']

    if password != password_confirm:
        return render_template('register.html', error='Пароли не совпадают.')

    password_hash = generate_password_hash(password, method='pbkdf2:sha256')

    with get_db() as db:
        user_exists = db.query(User).filter_by(username=username).first()
        if user_exists:
            return render_template('register.html', error='Такой пользователь уже есть.')

        email_exists = db.query(User).filter_by(email=email).first()
        if email_exists:
            return render_template('register.html', error='Такой email уже зарегистрирован.')

        new_user = User(username=username, email=email, password_hash=password_hash)
        db.add(new_user)
        db.commit()
        db.refresh(new_user)

        user_id = new_user.id
        user_name = new_user.username

        sid = secrets.token_hex(32)
        db.add(DbSession(session_id=sid, user_id=user_id))
        db.commit()

    session['session_id'] = sid
    session['user_id'] = user_id
    session['username'] = user_name

    return redirect('/')


@app.route('/login', methods=['GET', 'POST'])
def login():
    if request.method == 'GET':
        return render_template('login.html')

    username = request.form['username'].strip()
    password = request.form['password']

    with get_db() as db:
        user = db.query(User).filter_by(username=username).first()

        if user is None or not check_password_hash(user.password_hash, password):
            return render_template('login.html', error='Неверное имя или пароль.')

        user_id = user.id
        user_name = user.username

        sid = secrets.token_hex(32)
        db.add(DbSession(session_id=sid, user_id=user_id))
        db.commit()

    session['session_id'] = sid
    session['user_id'] = user_id
    session['username'] = user_name

    return redirect('/')


@app.route('/logout')
def logout():
    sid = session.get('session_id')
    if sid:
        with get_db() as db:
            db.query(DbSession).filter_by(session_id=sid).delete()
            db.commit()
    session.clear()
    return redirect('/')


@app.route('/tempr', methods=['GET', 'POST'])
def tempr():
    result = None
    comment = ''
    if request.method == 'POST':
        fuel_heat = float(request.form['fuel_heat'])
        air_excess = float(request.form['air_excess'])
        air_temp = float(request.form['air_temp'])
        comment = request.form.get('comment', '')
        result = calculate_tg(fuel_heat, air_excess, air_temp)
        with open(LOG_PATH, 'a', encoding='utf-8') as f:
            f.write(f"{g.current_user['username']}: Тг = {result} °C ({comment})\n")
    return render_template('tempr.html', result=result, comment=comment)


@app.route('/compare', methods=['GET', 'POST'])
def compare():
    comparison = None
    if request.method == 'POST':
        mode1 = {
            'fuel_heat': float(request.form['fuel_heat_1']),
            'air_excess': float(request.form['air_excess_1']),
            'air_temp': float(request.form['air_temp_1']),
        }
        mode2 = {
            'fuel_heat': float(request.form['fuel_heat_2']),
            'air_excess': float(request.form['air_excess_2']),
            'air_temp': float(request.form['air_temp_2']),
        }
        comparison = compare_modes(mode1, mode2)
        with open(LOG_PATH, 'a', encoding='utf-8') as f:
            f.write(f"{g.current_user['username']}: Сравнение Т1={comparison['t1']}, Т2={comparison['t2']}\n")
    return render_template('compare.html', comparison=comparison)


if __name__ == '__main__':
    app.run(debug=True)
