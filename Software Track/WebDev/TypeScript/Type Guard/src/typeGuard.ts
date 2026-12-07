const favHobbies:(hobby:string | string[]) => void = (hobby:string | string[]):void => {
    if(typeof hobby === 'string'){
        console.log(hobby);
    } else {
        hobby.map((h):void => {console.log(h);})
    }
    
}