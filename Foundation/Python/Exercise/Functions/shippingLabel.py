def shippingLabel(*args, **kwargs):
    for arg in args:
        print(arg, end=' ')
    print()
    
    print(f'{kwargs.get('locality')}, {kwargs.get('city')}')
    print(f'{kwargs.get('state')} - {kwargs.get('zip')}')

shippingLabel('Dr.', 'SpongBob', 'Dev', 'Squarepants', 'III',
            locality='Powai',
            city='Mumbai',
            state='Maharashtra',
            zip=400076)
