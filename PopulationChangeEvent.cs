/*
 * Authors: Joseif Kadouri 
 * Date: February 14th 2026
 * Name: Program.CS
 * Purpose: Defines a custom EventArgs class to store population change details
 *          and provide a formatted message when a city's population is updated.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanadianCitiesSystem
{
    /// <summary>
    /// Class to keep track of old verse new population and prints message when event occurs
    /// Implements EventArgs
    /// </summary>
    public class PopulationChangeEvent : EventArgs
    {
        //City and population members
        public string City { get; }
        public string Province { get; }
        public int OldPopulation { get; }
        public int NewPopulation { get; }
        public string FileType { get; }
        public string FileName { get; }

        //Message to be printed
        public string Message
        {
            get
            {
                return $"Population of {City}, {Province} in {FileType.ToUpper()} file successfully changed " +
                       $"from {OldPopulation:n0} to {NewPopulation:n0}.";
            }
        }

        //Constructor to make EventArgs object
        public PopulationChangeEvent(
            string city,
            string province,
            int oldPopulation,
            int newPopulation,
            string fileType,
            string fileName)
        {
            City = city;
            Province = province;
            OldPopulation = oldPopulation;
            NewPopulation = newPopulation;
            FileType = fileType;
            FileName = fileName;
        }
    }
}
