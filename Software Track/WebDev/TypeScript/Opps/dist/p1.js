class BankAccount {
    _balance = 0;
    set balance(balance) {
        if (balance < 0)
            throw new Error("Balance Cannot be negative");
        this._balance = balance;
    }
    get balance() {
        return this._balance;
    }
}
const acc = new BankAccount();
acc.balance = 1000;
console.log(acc.balance);
export {};
