class Temperature {
    _celsius = 0;
    set celsius(celsius) {
        this._celsius = celsius;
    }
    get celsius() {
        return this._celsius;
    }
    get fahrenheit() {
        return (9 / 5) * this._celsius + 32;
    }
    set fahrenheit(fahrenheit) {
        this._celsius = (fahrenheit * 5 / 9) - 32;
    }
}
const t1 = new Temperature();
t1.celsius = 0;
console.log(t1.celsius);
const t2 = new Temperature();
t2.fahrenheit = 0;
console.log(t2.celsius);
export {};
