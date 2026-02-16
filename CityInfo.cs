/*
 * Authors: Joseif Kadouri
 * Date: February 14th 2026
 * Name: CityInfo.CS
 * Purpose: Represents a city data model containing geographic and demographic information.
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanadianCitiesSystem
{
    public class CityInfo
    {
        //public properties holding city information 
        public int ID { get; set; }
        public string City { get; set; } = "";
        public string City_Ascii { get; set; } = "";
        public string Province_Abbrev { get; set; } = "";
        public string Province { get; set; } = "";
        public string Capital { get; set; } = ""; 
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Population { get; set; }
        public double Density { get; set; }

        //Public constructor
        public CityInfo(
            int id,
            string city,
            string cityAscii,
            string provinceAbbrev,
            string province,
            string capital,
            double latitude,
            double longitude,
            int population,
            double density)
        {
            ID = id;
            City = city;
            City_Ascii = cityAscii;
            Province_Abbrev = provinceAbbrev;
            Province = province;
            Capital = capital;
            Latitude = latitude;
            Longitude = longitude;
            Population = population;
            Density = density;
        }

        //overrided ToString to print the cities information 
        public override string ToString()
        {
            return
                    $"\nCity Ascii:       {City_Ascii}\n\n" +
                    $"Province:         {Province}\n" +
                    $"Population:       {Population:n0}\n" +
                    $"Pop. Density:     {Density:n2}\n" +
                    $"Latitude:         {Latitude:n2}\n" +
                    $"Longitude:        {Longitude:n2}\n";
        }
    }
}
