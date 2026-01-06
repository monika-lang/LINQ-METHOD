using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_METHOD
{
    internal class Order
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public DateTime OrderDate { get; set; }

        public Order() {
            string[] Names = { "SpaceX Falcon 9", "Boeing 747", "Tesla Powerpack", "CRISPR-Cas9 Gene Editing Kit", "Blue Origin New Shepard", "LIGO Gravitational Wave Detector", "IBM Quantum System One", "CERN Large Hadron Collider", "Airbus A380 Flight Simulator", "Northrop Grumman Global Hawk", "DARPA Robotics Challenge Kit", "Hubble Space Telescope Instruments", "Siemens MRI Scanner 3T", "GE Healthcare PET-CT Scanner", "Lockheed Martin F-35", "Orion Multi-Purpose Crew Vehicle", "Boston Dynamics Spot", "DeepMind AlphaFold Protein Folding Database", "MIT Cheetah Robot", "National Ignition Facility Laser", "JWST James Webb Space Telescope", "Hyperloop Pod Prototype", "ITER Tokamak Fusion Reactor", "Panthera Tigris Conservation Tracking Collar", "Boeing CST-100 Starliner", "Northrop Grumman Cygnus Cargo Module", "Space Shuttle Main Engine", "NASA Mars Rover Perseverance Instruments", "Quantum Annealer D-Wave Advantage", "ESA Gaia Space Observatory" };

            Random r = new Random();

            Name = Names[r.Next(Names.Length)];
        }

        public override string ToString()
        {
            return $@"
Name: {Name}
Price: {Price}
Order date: {OrderDate.Month}/{OrderDate.Day}/{OrderDate.Year}
";
        }
    }
}
