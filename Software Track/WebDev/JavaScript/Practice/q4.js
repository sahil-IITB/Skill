let marks = 90;
let grade;

if(marks <= 100 && marks >= 90){
    grade = 'A';
} else if (marks >= 70) {
    grade = 'B';
} else if (marks >= 60) {
    grade = 'C';
} else if (marks >= 50) {
    grade = 'D';
} else {
    grade = 'F';
}

console.log(grade);