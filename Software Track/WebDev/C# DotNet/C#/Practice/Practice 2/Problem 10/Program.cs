const int row = 5;
const int col = 6;

bool[,] seats = new bool[row,col];

for(int i = 0; i < row; i++)
{
    for(int j = 0; j < col; j++)
    {
        seats[i,j] = false;
    }
}

void displaySeats(bool[,] seats)
{
    for(int i = 0; i < row; i++)
    {
        for(int j = 0; j < col; j++)
        {
            Console.Write($"{seats[i,j]}\t");
        }
        Console.WriteLine();
    }
}

displaySeats(seats);

Console.WriteLine("Select Row and Col : ");
int selectedRow = Convert.ToInt32(Console.ReadLine());
int selectedCol = Convert.ToInt32(Console.ReadLine());
selectedCol--;
selectedRow--;

if(selectedRow < 0 || selectedRow >= row || selectedCol < 0 || selectedCol >= col)
{
    Console.WriteLine("Invalid seat selected");
}
else
{
    if(seats[selectedRow, selectedCol]) Console.WriteLine("Seat Unavailabe");
    else
    {
        seats[selectedRow, selectedCol] = true;
        Console.WriteLine("Booking Successful");
    }
}

int availableSeats = 0;

foreach(bool seat in seats)
{
    if(!seat) availableSeats++;
}

Console.WriteLine($"Available Seats : {availableSeats}");
