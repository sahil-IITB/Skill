ElectricMeter electricMeter = new ElectricMeter(10001, "Active", 230);
GasMeter gasMeter = new GasMeter(102, "Active", 2);

electricMeter.ActivateMeter();
electricMeter.DeactivateMeter();
electricMeter.DisplayMeterDetails();
electricMeter.CalculateBill();

gasMeter.ActivateMeter();
gasMeter.DeactivateMeter();
gasMeter.DisplayMeterDetails();
gasMeter.CalculateBill();

class Meter
{
    public int SerialNumber{get; set;}
    public string ReadingProperties {get; set;} = string.Empty;

    public Meter(int SerialNumber, string ReadingProperties)
    {
        this.SerialNumber = SerialNumber;
        this.ReadingProperties = ReadingProperties;
    }

    public void DisplayMeterDetails()
    {
        Console.WriteLine($"Serinal Number : {this.SerialNumber}\nReading Properties : {this.ReadingProperties}");
    }

    public void UpdateReading(string status)
    {
        this.ReadingProperties = status;
        this.DisplayMeterDetails();
    }

    public virtual void CalculateBill(){}
}

class ElectricMeter : Meter, IMeterOperations
{
    public double Voltage{get; set;}

    public ElectricMeter(int SerialNumber, string ReadingProperties, double Voltage) : base(SerialNumber, ReadingProperties)
    {
        this.Voltage = Voltage;
    }

    public override void CalculateBill()
    {
        Console.WriteLine($"Bill : voltage({this.Voltage}) x rate({1.5}) = {this.Voltage * 1.5}");
    }

    public void ActivateMeter()
    {
        UpdateReading("Active");
        Console.WriteLine("Meter Activated");
    }

    public void DeactivateMeter()
    {
        UpdateReading("Suspended");
        Console.WriteLine("Meter deactivated");
    }
}

class GasMeter : Meter, IMeterOperations
{
    public double Pressure{get; set;}

    public GasMeter(int SerialNumber, string ReadingProperties, double Pressure) : base(SerialNumber, ReadingProperties)
    {
        this.Pressure = Pressure;
    }

    public override void CalculateBill()
    {
        Console.WriteLine($"Bill : voltage({this.Pressure}) x rate({1.5}) = {this.Pressure * 1.5}");
    }

    public void ActivateMeter()
    {
        UpdateReading("Active");
        Console.WriteLine("Meter Activated");
    }

    public void DeactivateMeter()
    {
        UpdateReading("Suspended");
        Console.WriteLine("Meter deactivated");
    }
}


interface IMeterOperations
{
    public void ActivateMeter();
    public void DeactivateMeter();
}