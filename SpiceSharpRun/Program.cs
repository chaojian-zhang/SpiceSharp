using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

namespace SpiceSimulation
{
    class Program
    {
        static void Main(string[] args)
        {
            DC();
        }

        private static void Sample()
        {
            // Build the circuit
            var ckt = new Circuit(
                new VoltageSource("V1", "in", "0", 0.0),
                new Resistor("R1", "in", "out", 1.0e3),
                new Resistor("R2", "out", "0", 2.0e3)
                );

            // Create a DC sweep
            var dc = new DC("dc", "V1", 0.0, 5.0, 0.001);

            // Run the simulation, exporting data for each sweep point
            foreach (int _ in dc.Run(ckt))
            {
                Console.WriteLine(dc.GetVoltage("out"));
            }
        }

        public static void DC()
        {
            // Build the circuit
            var ckt = new Circuit(
                new VoltageSource("V1", "in", "0", 5.0),
                new Resistor("R1", "in", "out", 1.0e3),
                new Resistor("R2", "out", "0", 2.0e3)
                );
            // Create an Operating Point simulation
            var dc = new OP("my op");
            Export<double> currentExport = new RealPropertyExport(dc, "R1", "i");
            // Run the simulation
            foreach (int _ in dc.Run(ckt))
            {
                double voltage = dc.GetVoltage("out");
                double current = currentExport.Value;
                Console.WriteLine($"Out: {voltage} V, Current: {current} A");
            }

            // Per Sven: The simulation searches for the Operating Point of the circuit, 
            // which is the DC solution to the circuit without sweeping any parameters.            
        }
    }
}