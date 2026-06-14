def is_armstrong_number(number):
    digits = len(str(number))
    total = 0
    temp = number
    while (temp):
        digit = temp % 10
        total += digit ** digits
        temp = temp // 10
        
    if (total == number) or (number == 0):
        return True
    else:
        return False
