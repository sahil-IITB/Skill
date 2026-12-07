type PersonInfo = readonly [
    string,
    number,
    boolean
]

const displayPerson:(person:PersonInfo) => void = (person:PersonInfo):void => {
    const [name, age, hasDrivingLicense] = person;
    console.log(`Name : ${name} | Age : ${age} | Driving License : ${hasDrivingLicense}`);
}

const person:PersonInfo = ['Sahil', 24, true]

displayPerson(person);