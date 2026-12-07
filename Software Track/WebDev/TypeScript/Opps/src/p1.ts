class BankAccount {
    private _balance:number = 0;


    public set balance(balance:number){
        if(balance < 0) throw new Error("Balance Cannot be negative");
        this._balance = balance;
    }

    public get balance(){
        return this._balance;
    }
}

const acc = new BankAccount();
acc.balance = 1000;

console.log(acc.balance);
