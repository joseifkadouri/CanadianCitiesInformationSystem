/*
 * Authors: Joseif Kadouri
 * Date: February 14th 2026
 * Name: DataModeler.CS
 * Purpose: Parses city data from multiple file formats and builds the CityInfo dictionary
 *          while preventing duplicates and invalid entries.
 */

using CsvHelper;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.IO;

namespace CanadianCitiesSystem
{
    public class DataModeler
    {
        //Creating delegate for parsing different filenames
        public delegate void ParseDelegate(string fileName);

        //Dictionary to hold city object with key as city name
        private Dictionary<string, List<CityInfo>> _cities = new();

        /// <summary>
        /// Function to Parse a File and fills and returns the cityinfo after clearing it
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="fileType"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public Dictionary<string, List<CityInfo>> ParseFile(string fileName, string fileType)
        {
            //Clears previous city information incase the user is switching files 
            _cities.Clear();

            ParseDelegate parser;
            string type = fileType.Trim().ToLower();

            //calls corresponding function based on user fileType
            switch (type)
            {
                case "csv":
                    parser = ParseCSV;
                    break;
                case "json":
                    parser = ParseJSON;
                    break;
                case "xml":
                    parser = ParseXML;
                    break;
                default:
                    throw new ArgumentException("Invalid file type. Use csv, json, or xml.");
            }

            parser(fileName + "." + fileType);
            return _cities;
        }

        /// <summary>
        /// Parses XML and adds cities to the the dictionary
        /// </summary>
        /// <param name="fileName"></param>
        public void ParseXML(string fileName)
        {
            //Assigns data to a variable 
            var doc = XDocument.Load(fileName);

            //iterates through each city and parses data into corresponding variables and then calls addcity function 
            foreach (var n in doc.Descendants("canada_city"))
            {
                int id = (int?)n.Element("id") ?? 0;
                string city = (string?)n.Element("city") ?? "";
                string cityAscii = (string?)n.Element("city_ascii") ?? "";
                double lat = ParseDouble(n.Element("lat")?.Value);
                double lng = ParseDouble(n.Element("lng")?.Value);
                string provAbbrev = (string?)n.Element("province_abbrev") ?? "";
                string prov = (string?)n.Element("province") ?? "";
                string capital = (string?)n.Element("capital") ?? "";
                int pop = ParseInt(n.Element("population")?.Value);
                double density = ParseDouble(n.Element("density")?.Value);

                AddCity(new CityInfo(id, city, cityAscii, provAbbrev, prov, capital, lat, lng, pop, density));
            }
        }

        /// <summary>
        /// Parses JSON and adds cities to the the dictionary
        /// </summary>
        /// <param name="fileName"></param>
        public void ParseJSON(string fileName)
        {
            //Assigns data to variables 
            string json = File.ReadAllText(fileName);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var records = JsonSerializer.Deserialize<List<CityRecord>>(json, options) ?? new();

            //iterates through cities and parses data into corresponding variables and then calls addcity function 
            foreach (var record in records)
            {
                // Convert records to CityInfo and add to dictionary
                var city = new CityInfo(
                    record.id,
                    record.city,
                    record.city_ascii,
                    record.province_abbrev,
                    record.province,
                    record.capital,
                    record.lat,
                    record.lng,
                    record.population,
                    record.density
                );

                AddCity(city); //handles duplicates
            }
        }

        /// <summary>
        /// Parses CSV and adds cities to the the dictionary
        /// Uses CSVHelper to parse data 
        /// </summary>
        /// <param name="fileName"></param>
        public void ParseCSV(string fileName)
        {
            //Assigns data to variables 
            using var reader = new StreamReader(fileName);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

            //iterates through cities and parses data into corresponding variables and then calls addcity function 
            foreach (var r in csv.GetRecords<CityRecord>())
            {
                AddCity(new CityInfo(
                    r.id, r.city, r.city_ascii, r.province_abbrev, r.province,
                    r.capital ?? "", r.lat, r.lng, r.population, r.density
                ));
            }
        }

        //Helper methods 

        /// <summary>
        /// Adds city to the dictionary while doing data validation to avoid duplicates and bad entries
        /// </summary>
        /// <param name="city"></param>
        private void AddCity(CityInfo city)
        {
            //assigns key as city ascii 
            string key = (city.City_Ascii ?? "").Trim();
            //checks if empty
            if (string.IsNullOrWhiteSpace(key)) return;

            //checks if already exits, adds if doesnt 
            if (!_cities.TryGetValue(key, out var list))
            {
                list = new List<CityInfo>();
                _cities[key] = list;
            }

            // Avoid exact duplicate (same City_Ascii + province)
            bool exists = list.Any(c =>
                string.Equals(c.Province_Abbrev, city.Province_Abbrev, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(c.City, city.City, StringComparison.OrdinalIgnoreCase)
            );
            if (!exists)
                list.Add(city);
        }

        /// <summary>
        /// Parses Ints 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static int ParseInt(string? input)
        {
            int value;

            if (int.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                return value;
            else
                return 0;
        }

        /// <summary>
        /// Parses doubles
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        private static double ParseDouble(string? input)
        {
            double value;

            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                return value;
            else
                return 0.0;
        }


        //Special Paste JSON
        public class CityRecord
        {
            public int id { get; set; }
            public string city { get; set; } = "";
            public string city_ascii { get; set; } = "";
            public double lat { get; set; }
            public double lng { get; set; }
            public string province_abbrev { get; set; } = "";
            public string province { get; set; } = "";
            public string capital { get; set; } = "";
            public int population { get; set; }
            public double density { get; set; }
        }

    }
}
