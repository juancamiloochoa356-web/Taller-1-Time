using ConsoleApp1;

var t1 = new Time();
var t2 = new Time(14);
var t3 = new Time(9, 34);
var t4 = new Time(19, 45, 56);
var t5 = new Time(23, 3, 45, 678);

Time[] times = { t1, t2, t3, t4, t5 };

foreach (Time time in times)
{
    Console.WriteLine($"Time: {time}");
    Console.WriteLine($"Milliseconds: {time.ToMilliseconds():N0}");
    Console.WriteLine($"Seconds     : {Math.Truncate(time.ToSeconds()):N0}");
    Console.WriteLine($"Minutes     : {Math.Truncate(time.ToMinutes()):N0}");
    Console.WriteLine($"Add         : {time.Add(t3)}");
    Console.WriteLine($"Is Other day: {time.IsOtherDay(t4)}");
    Console.WriteLine();
}

try
{
    var t6 = new Time(45, -7, 90, -87);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}