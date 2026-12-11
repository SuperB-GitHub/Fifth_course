def calculate_tg(fuel_heat: float, air_excess: float, air_temp: float) -> float:
    base_temp = (fuel_heat * 0.048) / max(air_excess, 0.5)
    air_boost = air_temp * 0.65
    return round(base_temp + air_boost, 2)


def compare_modes(mode1: dict, mode2: dict) -> dict:
    t1 = calculate_tg(mode1["fuel_heat"], mode1["air_excess"], mode1["air_temp"])
    t2 = calculate_tg(mode2["fuel_heat"], mode2["air_excess"], mode2["air_temp"])
    return {
        "t1": t1,
        "t2": t2,
        "diff": round(t2 - t1, 2),
    }
