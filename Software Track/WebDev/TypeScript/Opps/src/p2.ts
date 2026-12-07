class Temperature {
    private _celsius:number = 0;

    public set celsius(celsius:number){
        this._celsius = celsius;
    }

    public get celsius(){
        return this._celsius;
    }

    public get fahrenheit(){
        return (9/5) * this._celsius + 32;
    }

    public set fahrenheit(fahrenheit:number){
        this._celsius = (fahrenheit * 5/9) - 32;
    }
}

const t1 = new Temperature();

t1.celsius = 0;
console.log(t1.celsius);

const t2 = new Temperature();
t2.fahrenheit = 0
console.log(t2.celsius);
