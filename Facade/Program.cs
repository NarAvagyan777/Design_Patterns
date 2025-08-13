using System;

public class Cpu {
    public void Freeze () {
        Console.WriteLine("Freeze...");
    }
    public void Execute () {
        Console.WriteLine("Execute...");
    }
}
public class Memory {
    public void Load (int address, string data) {
        Console.WriteLine($"Load {address}");
    }
}
public class HardDrive { 
    public string Read (int sector, int size) {
        return $"{sector}  -- {size}";
    }
}
public class Gpu {
    public void Initializer() {
        Console.WriteLine("Starting");
    }
}


public class ComputerFacade {
    private Cpu cpu;
    private Memory memory;
    private Gpu gpu;
    private HardDrive harddrive;

    public ComputerFacade(Cpu cpu, Memory memory, Gpu gpu, HardDrive harddrive) {
        this.cpu = cpu;
        this.memory = memory;
        this.gpu = gpu;
        this.harddrive = harddrive;
    }
    public void Start() {
        cpu.Freeze();
        memory.Load(0, harddrive.Read(0,100));
        gpu.Initializer();
        cpu.Execute();
    }
}
class Program {
     static void Main(string[] args) {
        var Cpu = new Cpu();
        var Memory = new Memory();
        var Gpu = new Gpu();
        var HardDrive = new HardDrive();

        var res = new ComputerFacade(Cpu, Memory, Gpu, HardDrive);
        res.Start();
     }
}
