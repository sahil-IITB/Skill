def day_of_week(day):
    match day:
        case 1 : return 'Its a Sunday'
        case 2 : return 'Its a Monday'
        case 3 : return 'Its a Tuesday'
        case 4 : return 'Its a Wednesday'
        case 5 : return 'Its a Thursday'
        case 6 : return 'Its a Friday'
        case 7 : return 'Its a Saturday'
        case _ : return 'Not a valid Day'
        
print(day_of_week('asjdnakjdfnkjewf'))