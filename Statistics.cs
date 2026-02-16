/*
 * Authors: Joseif Kadouri
 * Date: February 14th 2026
 * Name: Statistics.CS
 * Purpose: Provides all query/report operations for the Canadian Cities Information System by
 *          loading city data, performing calculations, and raising events when population data changes.
 */

using CsvHelper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.Enumeration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using static CanadianCitiesSystem.DataModeler;

namespace CanadianCitiesSystem
{
    //Enum to hold the Location Direction
    public enum LocationDirection
    {
        North_Of,
        South_Of,
        East_Of,
        West_Of
    }

    /// <summary>
    /// Class to calculate, print, query, data from selected Canadian city data files
    /// </summary>
    public class Statistics
    {
        //Holds city information
        private Dictionary<string, List<CityInfo>> _cities = new();

        //Event and event holder 
        public delegate void PopulationEventHandler(object source, PopulationChangeEvent args);
        public event PopulationEventHandler? PopulationChanged;

        //file name information
        private string _fileName;
        private string _fileType;

        //Public Constructor to create a data modeler to populate _cities
        public Statistics(string fileName, string fileType) 
        {
            DataModeler modeler = new DataModeler();
            _cities = modeler.ParseFile(fileName, fileType);
            _fileName = fileName;
            _fileType = fileType;
        }

        //City Methods 

        /// <summary>
        /// Prints all information of city, if duplicate cities prints both city information, and has bad entry validation
        /// </summary>
        /// <param name="cityName"></param>
        public void ReportCityInformation(string cityName)
        {
            //checks how many matches exits and assigns the cities to the variable 
            var matches = GetMatches(cityName);

            //checks for incorrect input
            if (matches.Count == 0)
            {
                Console.Write($"'{cityName}' not found. Enter another city name: ");
                ReportCityInformation((Console.ReadLine() ?? "").Trim());
                return;
            }

            //prints city information by calling its to string method 
            Console.WriteLine($"\nNumber of matches: {matches.Count}\n");
            for (int i = 0; i < matches.Count; i++)
            {
                CityInfo city = matches[i];
                Console.WriteLine($"{i + 1}. {city.City}, {city.Province}");
                Console.WriteLine(city.ToString());
            }
        }

        /// <summary>
        /// Compares population density of two cities, if duplicate cities are called, it forces user to choose one, and has bad entry validation 
        /// </summary>
        /// <param name="cityOne"></param>
        /// <param name="cityTwo"></param>
        public void ComparePopulationDensity(string cityOne, string cityTwo)
        {
            //checks for single city name, and confirms which city while handling bad input data 
            CityInfo firstCity = ResolveSingleCity(cityOne, "Enter first city name: ");
            CityInfo secondCity = ResolveSingleCity(cityTwo, "Enter second city name: ");

            //prints population density of each city
            Console.WriteLine();
            Console.WriteLine($"{firstCity.City}, {firstCity.Province} has a population density of {firstCity.Density:n0} people per sq. km.");
            Console.WriteLine($"{secondCity.City}, {secondCity.Province} has a population density of {secondCity.Density:n0} people per sq. km.");
            Console.WriteLine();

            //compares population density of the cities
            if (Math.Abs(firstCity.Density - secondCity.Density) < 0.000001)
                Console.WriteLine("Both cities have the same population density.");
            else if (firstCity.Density > secondCity.Density)
                Console.WriteLine($"{firstCity.City}, {firstCity.Province} has the higher population density.");
            else
                Console.WriteLine($"{secondCity.City}, {secondCity.Province} has the higher population density.");
        }

        /// <summary>
        /// Finds city in dictionary by city name and reports the straightline distance 
        /// between two cities using latitude and longitude data from cityinfo 
        /// </summary>
        /// <param name="cityOne"></param>
        /// <param name="cityTwo"></param>
        public void ReportDistanceBetweenCities(string cityOne, string cityTwo)
        {

          //checks for single city name, and confirms which city while handling bad input data 
            CityInfo firstCity = ResolveSingleCity(cityOne, "Enter first city name: ");
            CityInfo secondCity = ResolveSingleCity(cityTwo, "Enter second city name: ");

            //Calls function that checks the distance between two cities and assigns it to a var 
            double km = HaversineKm(firstCity.Latitude, firstCity.Longitude, secondCity.Latitude, secondCity.Longitude);

            //prints the distance
            Console.WriteLine();
            Console.WriteLine($"Straight-line distance between {firstCity.City}, {firstCity.Province} and {secondCity.City}, {secondCity.Province}:");
            Console.WriteLine($"{km:n2} km");


        }

        /// <summary>
        /// Opens google maps with the city inputed to show city on the map 
        /// </summary>
        /// <param name="cityName"></param>
        public void ShowCityOnMap(string cityName)
        {
            //checks for single city name, and confirms which city while handling bad input data 
            CityInfo city = ResolveSingleCity(cityName, "Enter city name: ");

            //Opens city on google maps using city name and province 
            string locationQuery = $"{city.City}, {city.Province}";
            string url = $"https://www.google.com/maps?q={System.Net.WebUtility.UrlEncode(locationQuery)}";

            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                Console.WriteLine($"Opening Google Maps for '{locationQuery}' in your browser.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not open browser: {ex.Message}");
            }
        }

        /// <summary>
        /// Adjusts population size of a city by asking user input and then changing the population 
        /// and density in the Data file and the dictionary
        /// </summary>
        /// <param name="cityName"></param>
        public void AdjustCityPopulation(string cityName)
        {
            //checks for single city name, and confirms which city while handling bad input data 
            CityInfo city = ResolveSingleCity(cityName, "Enter city name: ");

            //saves old population
            int oldPop = city.Population;
            double oldDensity = city.Density;

            Console.WriteLine();
            Console.WriteLine($"Changing the population figure for {city.City}, {city.Province}...");
            Console.WriteLine($"Current Population: {oldPop:n0}");

            //prompt for new population (requirement says prompt user)
            int revisedPop;

            while (true)
            {
                Console.Write("Revised Population: ");
                string input = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(input, out revisedPop) && revisedPop >= 0)
                    break;

                Console.WriteLine("Invalid population. Please enter a whole number 0 or greater, no commas.");
            }

            Console.WriteLine();

            //update density using formula
            double newDensity = (oldPop == 0) ? oldDensity : oldDensity * ((double)revisedPop / oldPop);

            //update dictionary
            city.Population = revisedPop;
            city.Density = newDensity;

            //update the CURRENT file only 
            string fType = (_fileType ?? "").Trim().ToLower();
            bool updated = fType switch
            {
                "csv" => UpdateCsv(_fileName + ".csv", city, revisedPop, newDensity),
                "json" => UpdateJson(_fileName + ".json", city, revisedPop, newDensity),
                "xml" => UpdateXml(_fileName + ".xml", city, revisedPop, newDensity),
                _ => false
            };

            if (!updated)
            {
                Console.WriteLine("Population updated in memory, but the data file could not be updated (check file type/path).");
                return;
            }

            //fires event notification with old + new population
            var evt = new PopulationChangeEvent(
                city.City,
                city.Province,
                oldPop,
                revisedPop,
                _fileType.Trim(),
                _fileName
            );

            PopulationChanged?.Invoke(this, evt);
        }

        // Province Methods

        /// <summary>
        /// Reports all cities in a province by taking in the abbreviation of the province
        /// </summary>
        /// <param name="provinceAbbrev"></param>
        public void ReportAllCities(string provinceAbbrev)
        {
            //checks for single province name through the abbreviation given 
            string prov = ResolveProvinceAbbrev(provinceAbbrev);
            
            //calls method to get all the cities from the province and orders them in alphabetic order
            var cities = GetCitiesByProvince(prov)
                .OrderBy(city => city.City)          // alphabetical
                .ThenBy(city => city.Population)     // tie-breaker by populatioon
                .ToList();
            
            //prints province and cities with count of cities
            string fullProvinceName = cities.First().Province;
            Console.WriteLine($"\nThe following cities are in {fullProvinceName}...\n");

            foreach (var city in cities)
            {
                Console.WriteLine($"{city.City}");
            }

            Console.WriteLine($"\n{cities.Count} cities found.\n");

        }

        /// <summary>
        /// Reports the largest city in a province by taking in the abbreviation of the province
        /// </summary>
        /// <param name="provinceAbbrev"></param>
        public void ReportLargestCity(string provinceAbbrev)
        {
            //checks for single province name through the abbreviation given 
            string prov = ResolveProvinceAbbrev(provinceAbbrev);

            //calls method to get all the cities from the province and orders them in alphabetic order
            var cities = GetCitiesByProvince(prov).ToList();

            //finds largest city by ordering province by population and then selecting first item
            var largest = cities
                .OrderByDescending(city => city.Population)
                .ThenBy(city => city.City)
                .First();

            Console.WriteLine($"The largest city in {largest.Province} is {largest.City} with a population of {largest.Population:n0}\n");
        }

        /// <summary>
        /// Reports the smallest city in a province by taking in the abbreviation of the province
        /// </summary>
        /// <param name="provinceAbbrev"></param>       
        public void ReportSmallestCity(string provinceAbbrev)
        {
            //checks for single province name through the abbreviation given 
            string prov = ResolveProvinceAbbrev(provinceAbbrev);

            //calls method to get all the cities from the province and orders them in alphabetic order
            var cities = GetCitiesByProvince(prov).ToList();

            //finds smallest city by ordering province by descending population and then selecting first item
            var smallest = cities
                .OrderBy(city => city.Population)
                .ThenBy(city => city.City)
                .First();

            Console.WriteLine($"The smallest city in {smallest.Province} is {smallest.City} with a population of {smallest.Population:n0}\n");

        }

        /// <summary>
        /// Reports the capital city in a province by taking in the abbreviation of the province
        /// </summary>
        /// <param name="provinceAbbrev"></param>         
        public void ReportCapital(string provinceAbbrev)
        {
            //checks for single province name through the abbreviation given 
            string prov = ResolveProvinceAbbrev(provinceAbbrev);

            //calls method to get all the cities from the province and orders them in alphabetic order
            var cities = GetCitiesByProvince(prov).ToList();

            //finds capital city by looking for city with admin tag
            var capital = cities.FirstOrDefault(city =>
                string.Equals(city.Capital, "admin", StringComparison.OrdinalIgnoreCase));

            //checks for null 
            if (capital == null)
            {
                capital = cities.FirstOrDefault(city => !string.IsNullOrWhiteSpace(city.Capital));
            }

            if (capital == null)
            {
                Console.WriteLine();
                Console.WriteLine($"No capital field found for province {prov} in the current dataset.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"The capital city of {capital.Province} is {capital.City}.");
            Console.WriteLine($"It's coordinates are {capital.Latitude:n4} degrees latitude, {capital.Longitude:n4} longitude.\n");
        }

        /// <summary>
        /// Reports the population of a province by taking in the abbreviation of the province
        /// </summary>
        /// <param name="provinceAbbrev"></param>
        public void ReportProvincialPopulation(string provinceAbbrev)
        {
            //checks for single province name through the abbreviation given 
            string prov = ResolveProvinceAbbrev(provinceAbbrev);

            //calls method to get all the cities from the province and orders them in alphabetic order
            var cities = GetCitiesByProvince(prov).ToList();

            //finds sum of all populations
            long total = cities.Sum(city => (long)city.Population);
            string fullProvinceName = cities.First().Province;

            Console.WriteLine();
            Console.WriteLine($"Total population of the {cities.Count} cities in {fullProvinceName} is {total:n0}. \n");
        }


        //General Methods

        /// <summary>
        /// Finds and reports how many cities exists from a certain direction from a certain coordinate, dictated by the user
        /// </summary>
        /// <param name="direction"></param>
        /// <param name="value"></param>
        public void ReportCitiesByLocation(LocationDirection direction, double value)
        {
            // Pull all cities from the dictionary
            var allCities = _cities.Values.SelectMany(list => list);

            //checks which enum was selected and gets all cities where coordinate are smaller or bigger than depending on selected enum
            IEnumerable<CityInfo> matches = direction switch
            {
                LocationDirection.North_Of => allCities.Where(city => city.Latitude > value),
                LocationDirection.South_Of => allCities.Where(city => city.Latitude < value),
                LocationDirection.East_Of => allCities.Where(city => city.Longitude > value),
                LocationDirection.West_Of => allCities.Where(city => city.Longitude < value),
                _ => Enumerable.Empty<CityInfo>()
            };

            //orders results
            var results = matches
                .OrderBy(city => city.Province)  // nicer output
                .ThenBy(city => city.City)
                .ToList();

            Console.WriteLine();

            //build a readable description like: "north of latitude 46.5"
            string axis = (direction == LocationDirection.North_Of || direction == LocationDirection.South_Of)
                ? "latitude"
                : "longitude";

            string dirText = direction switch
            {
                LocationDirection.North_Of => "north of",
                LocationDirection.South_Of => "south of",
                LocationDirection.East_Of => "east of",
                LocationDirection.West_Of => "west of",
                _ => ""
            };

            Console.WriteLine($"Found {results.Count} cities {dirText} {value:n2} {axis}...\n");

            foreach (var city in results)
            {
                Console.WriteLine($"{city.City}, {city.Province}");
            }
        }

        // ------------------      Helper Methods --------------

        /// <summary>
        /// Haversine formula (distance on a sphere) - returns kilometers
        /// </summary>
        /// <param name="lat1"></param>
        /// <param name="lon1"></param>
        /// <param name="lat2"></param>
        /// <param name="lon2"></param>
        /// <returns></returns>
        private static double HaversineKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double EarthRadiusKm = 6371.0;

            static double ToRadians(double degrees) => degrees * (Math.PI / 180.0);

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return EarthRadiusKm * c;
        }

        /// <summary>
        ///  Validates and gets cites based on city name passed 
        /// </summary>
        /// <param name="userCity"></param>
        /// <returns></returns>
        private List<CityInfo> GetMatches(string userCity)
        {
            if (string.IsNullOrWhiteSpace(userCity)) return new List<CityInfo>();

            string input = userCity.Trim();

            // 1) direct key match (user typed ascii name)
            if (_cities.TryGetValue(input, out var list))
                return list;

            // 2) case insensitive key match
            var key = _cities.Keys.FirstOrDefault(keys =>
                string.Equals(keys, input, StringComparison.OrdinalIgnoreCase));

            if (key != null)
                return _cities[key];

            // 3) match by City field
            foreach (var pair in _cities)
            {
                if (pair.Value.Any(city => string.Equals(city.City, input, StringComparison.OrdinalIgnoreCase)))
                    return pair.Value;
            }

            return new List<CityInfo>();
        }

        /// <summary>
        /// Checks if city exists, if multiple cities with same name exists, and prompts user for clarification 
        /// </summary>
        /// <param name="cityName"></param>
        /// <param name="promptIfMissing"></param>
        /// <returns></returns>
        private CityInfo ResolveSingleCity(string cityName, string promptIfMissing)
        {
            while (true)
            {
                string input = (cityName ?? "").Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.Write(promptIfMissing);
                    cityName = (Console.ReadLine() ?? "").Trim();
                    continue;
                }

                var matches = GetMatches(input);

                if (matches.Count == 0)
                {
                    Console.Write($"'{input}' not found. Enter another city name: ");
                    cityName = (Console.ReadLine() ?? "").Trim();
                    continue;
                }

                if (matches.Count == 1)
                    return matches[0];

                // Multiple matches: let user choose which one
                Console.WriteLine($"\n{matches.Count} cities named {matches[0].City} \n");
                for (int i = 0; i < matches.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {matches[i].City}, {matches[i].Province} ({matches[i].Province_Abbrev})");
                }

                Console.Write("\nEnter the number of the city you want: ");
                string choice = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(choice, out int idx) && idx >= 1 && idx <= matches.Count)
                    return matches[idx - 1];

                Console.WriteLine("Invalid selection. Try again.\n");
                // keep looping
            }
        }

        /// <summary>
        /// Updates JSON file with updated population and density 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="target"></param>
        /// <param name="newPop"></param>
        /// <param name="newDensity"></param>
        /// <returns></returns>
        private bool UpdateJson(string path, CityInfo target, int newPop, double newDensity)
        {
            try
            {
                string json = File.ReadAllText(path);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var list = JsonSerializer.Deserialize<List<CityRecord>>(json, options) ?? new List<CityRecord>();

                foreach (var r in list)
                {
                    if (string.Equals(r.city_ascii, target.City_Ascii, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(r.province_abbrev, target.Province_Abbrev, StringComparison.OrdinalIgnoreCase))
                    {
                        r.population = newPop;
                        r.density = newDensity;
                        break;
                    }
                }

                File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates CSV file with updated population and density 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="target"></param>
        /// <param name="newPop"></param>
        /// <param name="newDensity"></param>
        /// <returns></returns>
        private bool UpdateCsv(string path, CityInfo target, int newPop, double newDensity)
        {
            try
            {
                List<CityRecord> records;
                using (var reader = new StreamReader(path))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    records = csv.GetRecords<CityRecord>().ToList();
                }

                foreach (var record in records)
                {
                    if (string.Equals(record.city_ascii, target.City_Ascii, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals(record.province_abbrev, target.Province_Abbrev, StringComparison.OrdinalIgnoreCase))
                    {
                        record.population = newPop;
                        record.density = newDensity;
                        break;
                    }
                }

                using (var writer = new StreamWriter(path))
                using (var csvOut = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csvOut.WriteRecords(records);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Updates XML file with updated population and density 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="target"></param>
        /// <param name="newPop"></param>
        /// <param name="newDensity"></param>
        /// <returns></returns>
        private bool UpdateXml(string path, CityInfo target, int newPop, double newDensity)
        {
            try
            {
                var doc = XDocument.Load(path);

                var node = doc.Descendants("canada_city")
                    .FirstOrDefault(n =>
                        string.Equals((string?)n.Element("city_ascii") ?? "", target.City_Ascii, StringComparison.OrdinalIgnoreCase) &&
                        string.Equals((string?)n.Element("province_abbrev") ?? "", target.Province_Abbrev, StringComparison.OrdinalIgnoreCase));

                if (node == null) return false;

                node.SetElementValue("population", newPop.ToString(CultureInfo.InvariantCulture));
                node.SetElementValue("density", newDensity.ToString(CultureInfo.InvariantCulture));

                doc.Save(path);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// gets all cities 
        /// </summary>
        /// <returns></returns>
        private IEnumerable<CityInfo> AllCities()
             => _cities.Values.SelectMany(list => list);

        /// <summary>
        /// Returns cities matching province abbrev
        /// </summary>
        /// <param name="provAbbrev"></param>
        /// <returns></returns>
        private IEnumerable<CityInfo> GetCitiesByProvince(string provAbbrev)
        {
            return AllCities()
                .Where(city => string.Equals(city.Province_Abbrev, provAbbrev, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Prompts and validates until user provides a valid 2 letter abbrev that exists in loaded data
        /// </summary>
        /// <param name="provinceAbbrev"></param>
        /// <returns></returns>
        private string ResolveProvinceAbbrev(string provinceAbbrev)
        {
            while (true)
            {
                string input = (provinceAbbrev ?? "").Trim().ToUpperInvariant();

                if (input.Length != 2)
                {
                    Console.Write("Enter a valid 2-letter province abbreviation (e.g., ON): ");
                    provinceAbbrev = (Console.ReadLine() ?? "").Trim();
                    continue;
                }

                bool exists = AllCities().Any(city =>
                    string.Equals(city.Province_Abbrev, input, StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    Console.Write($"'{input}' not found. Enter another province abbreviation: ");
                    provinceAbbrev = (Console.ReadLine() ?? "").Trim();
                    continue;
                }

                return input;
            }
        }

    }
}
