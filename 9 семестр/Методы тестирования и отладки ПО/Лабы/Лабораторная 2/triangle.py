def classify_triangle(a, b, c):
  """
    Классифицирует треугольник по трём сторонам.

    Возвращает:
        "Equilateral"  : равносторонний
        "Isosceles"    : равнобедренный (но не равносторонний)
        "Scalene"      : разносторонний
        "InvalidInput" : недопустимый ввод (<= 0, не int, bool)
        "NotATriangle" : стороны не образуют треугольник (нарушено неравенство треугольника)
    """
  # 1. Проверка типа (исключаем bool, так как в Python bool наследуется от int)
  if not all(
      isinstance(side, int) and not isinstance(side, bool) for side in (a, b, c)
  ):
    return "InvalidInput"

  # 2. Проверка на положительность сторон
  if any(side <= 0 for side in (a, b, c)):
    return "InvalidInput"

  # 3. Проверка неравенства треугольника
  if a + b <= c or a + c <= b or b + c <= a:
    return "Не треугольник"

  # 4. Определение типа треугольника
  if a == b == c:
    return "Равносторонний"
  elif a == b or b == c or a == c:
    return "Равнобедренный"
  else:
    return "Разносторонний"


if __name__ == "__main__":
  print(classify_triangle(7, 7, 14)) 
  print(classify_triangle(5, 5, 5)) 
  print(classify_triangle(5, 5, 8)) 
  print(classify_triangle(3, 4, 5))