function numberOfVowels(sentence){
    let count = 0;
    for(let char of sentence.toLowerCase()){
        (char == 'a' || char == 'e' || char == 'i' || char == 'o' || char == 'u') ? count++ : "";
    }
    return count;
}

const numberofVowelsArrow = (sentence) => {
    let count = 0;
    for(let char of sentence.toLowerCase()){
        (char == 'a' || char == 'e' || char == 'i' || char == 'o' || char == 'u') ? count++ : "";
    }
    return count;
}

console.log(numberOfVowels("AEIOUdsfheurh"));
console.log(numberofVowelsArrow("AEIOU"));