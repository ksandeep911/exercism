def square(number):
    if 0 < number <= 64:
        return 2 ** (number - 1)
    else:
        raise ValueError("square must be between 1 and 64")


def total():
    grains = 0
    for i in range(1, 65):
        grains += square(i)

    return grains
