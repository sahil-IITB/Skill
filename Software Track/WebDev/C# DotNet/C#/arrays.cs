int[] nums = {1,2,3,4};

foreach(int num in nums)
{
    Console.WriteLine(num);
}

Console.WriteLine(nums[0]);

Console.WriteLine(nums.Length);

int[,] t = {
    {1, 2, 3, 4},
    {1, 2, 3, 4}
};

foreach(int val in t)
{
    Console.WriteLine(val);
}