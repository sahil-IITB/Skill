class User{
    constructor(name, email) {
        this.name = name;
        this.email = email;
    }

    viewData(){
        console.log(`Name : ${this.name} | Email : ${this.email}`);
    }
}

class Admin extends User{
    editData(name=super.name, email=super.email){
        super.name = name;
        super.email = email;
        super.viewData();
    }
}

let student = new User("Sahil", "abc@gmail.com");

const admin = new Admin("Sahil", "abc@abc.com")

student.viewData();
admin.editData("abc", undefined);