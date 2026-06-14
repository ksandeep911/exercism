def square_of_sum(number):
    total_sum = 0
    for num in range(1, number+1):
        total_sum += num

    return total_sum * total_sum


def sum_of_squares(number):
    total_sum = 0
    for num in range(1, number+1):
        num_square = num * num
        total_sum += num_square

    return total_sum


def difference_of_squares(number):
    return square_of_sum(number) - sum_of_squares(number)
