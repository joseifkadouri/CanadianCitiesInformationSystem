/*
 * Authors: Joseif Kadouri
 * Date: February 14th 2026
 * Name: Program.CS
 * Purpose: Entry point for the Canadian Cities Information System.
 *          Manages user interaction, menu navigation, and coordinates with the Statistics class for queries.
 */

namespace CanadianCitiesSystem
{
    public class Program
    {
        //Intialize private members
        private const string _appTitle = "Canadian Cities Information System v1.0";
        private static string _currentFileName = "canadacities";
        private static string _currentFileType = "NONE";
        private static Statistics? _stats;

        /// <summary>
        /// Main method with loop to keep user in interface 
        /// </summary>
        public static void Main()
        {
            //selecting which data file to use 
            DataSourceSelectionScreen();

            while (true)
            {
                //prints main options screen and saves user input
                int choice = MainOptionsScreen();

                switch (choice)
                {
                    case 1: CityOptionsLoop(); 
                        break;
                    case 2: ProvinceOptionsLoop(); 
                        break;
                    case 3: GeneralOptionsLoop(); 
                        break;
                    case 4: DataSourceSelectionScreen(); 
                        break;
                    case 5: 
                        return;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Prints on screen different options for user to choose which data file to use
        /// Sets the intialize statistics object with user selected data file
        /// </summary>
        private static void DataSourceSelectionScreen()
        {
            while (true)
            {
                PrintHeader(pageTitle: "", dataFormat: _currentFileType, wide: false);

                Console.WriteLine("Data source selection...\n");
                Console.WriteLine($"1. CSV  - {_currentFileName}.csv");
                Console.WriteLine($"2. JSON - {_currentFileName}.json");
                Console.WriteLine($"3. XML  - {_currentFileName}.xml\n");

                //Calls function to read int, handles out of range and other validations
                int selection = ReadIntInRange("Enter your selection: ", 1, 3);

                _currentFileType = selection switch
                {
                    1 => "CSV",
                    2 => "JSON",
                    3 => "XML",
                    _ => "NONE"
                };

                // Load stats and hooks the event
                _stats = new Statistics(_currentFileName, _currentFileType.ToLower());
                _stats.PopulationChanged += Stats_PopulationChanged;

                Console.WriteLine();
                return;
            }
        }

        /// <summary>
        /// Main Options screen
        /// </summary>
        /// <returns></returns>
        private static int MainOptionsScreen()
        {
            PrintHeader(pageTitle: "", dataFormat: _currentFileType, wide: false);

            Console.WriteLine("Main Options...\n");
            Console.WriteLine("1. Query by City");
            Console.WriteLine("2. Query by Province");
            Console.WriteLine("3. General Queries");
            Console.WriteLine("4. Change Data Source");
            Console.WriteLine("5. Exit the Program\n");

            //Calls function to read int, handles out of range and other validations
            return ReadIntInRange("Enter your selection: ", 1, 5);
        }

        /// <summary>
        /// Prints city option and takes in user choice, loops to keep user in this screen when exited from specific
        /// selection. 
        /// </summary>
        private static void CityOptionsLoop()
        {
            while (true)
            {
                PrintHeader(pageTitle: "", dataFormat: _currentFileType, wide: false);

                Console.WriteLine("City Options...\n");
                Console.WriteLine("1. City Information");
                Console.WriteLine("2. Compare Population Density");
                Console.WriteLine("3. Distance Between Cities");
                Console.WriteLine("4. Show City on Map");
                Console.WriteLine("5. Adjust Population");
                Console.WriteLine("6. Back to Main Options\n");

                //Calls function to read int, handles out of range and other validations
                int choice = ReadIntInRange("Enter your selection: ", 1, 6);

                //Exits loop and goes back to main selection page
                if (choice == 6) 
                    return;

                switch (choice)
                {
                    //Asks for user input for city information and prints corresponding stats reporting function 
                    case 1:
                        PrintHeader("CITY INFORMATION", _currentFileType, wide: true);
                        Console.Write("\nEnter city name: ");
                        _stats!.ReportCityInformation(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for city density and prints corresponding stats reporting function 
                    case 2:
                        PrintHeader("COMPARE POPULATION DENSITY", _currentFileType, wide: true);
                        Console.Write("\nEnter first city name: ");
                        string c1 = Console.ReadLine() ?? "";
                        Console.Write("Enter second city name: ");
                        string c2 = Console.ReadLine() ?? "";
                        Console.WriteLine();
                        _stats!.ComparePopulationDensity(c1, c2);
                        Pause();
                        break;

                    //Asks for user input for city distance and prints corresponding stats reporting function 
                    case 3:
                        PrintHeader("DISTANCE BETWEEN CITIES", _currentFileType, wide: true);
                        Console.Write("\nEnter first city name: ");
                        string d1 = Console.ReadLine() ?? "";
                        Console.Write("Enter second city name: ");
                        string d2 = Console.ReadLine() ?? "";
                        Console.WriteLine();
                        _stats!.ReportDistanceBetweenCities(d1, d2);
                        Pause();
                        break;

                    //Asks for user input for city information and shows city on browser
                    case 4:
                        PrintHeader("SHOW CITY ON MAP", _currentFileType, wide: false);
                        Console.Write("\nEnter city name: ");
                        _stats!.ShowCityOnMap(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for population change data and calls function to change the population 
                    case 5:
                        PrintHeader("ADJUST CITY POPULATION", _currentFileType, wide: true);
                        Console.Write("\nEnter city name: ");
                        _stats!.AdjustCityPopulation(Console.ReadLine() ?? "");
                        Pause();
                        break;
                }
            }
        }

        /// <summary>
        /// Prints province option and takes in user choice, loops to keep user in this screen when exited from specific
        /// selection. 
        /// </summary>
        private static void ProvinceOptionsLoop()
        {
            while (true)
            {
                PrintHeader(pageTitle: "", dataFormat: _currentFileType, wide: false);

                Console.WriteLine("Province Options...\n");
                Console.WriteLine("1. All Cities");
                Console.WriteLine("2. Largest City");
                Console.WriteLine("3. Smallest City");
                Console.WriteLine("4. Capital City");
                Console.WriteLine("5. Province Population");
                Console.WriteLine("6. Back to Main Options\n");

                //Calls function to read int, handles out of range and other validations
                int choice = ReadIntInRange("Enter your selection: ", 1, 6);

                //Exits loop and goes back to main selection page
                if (choice == 6) 
                    return;

                switch (choice)
                {
                    //Asks for user input for province information and calls stats function to find and print all cities in province
                    case 1:
                        PrintHeader("ALL CITIES", _currentFileType, wide: false);
                        Console.Write("\nEnter 2-letter province abbreviation: ");
                        _stats!.ReportAllCities(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for province information and calls stats function to find and print largest city in province
                    case 2:
                        PrintHeader("LARGEST CITY", _currentFileType, wide: false);
                        Console.Write("\nEnter 2-letter province abbreviation: ");
                        _stats!.ReportLargestCity(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for province information and calls stats function to find and print largest city in province
                    case 3:
                        PrintHeader("SMALLEST CITY", _currentFileType, wide: false);
                        Console.Write("\nEnter 2-letter province abbreviation: ");
                        _stats!.ReportSmallestCity(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for province information and calls stats function to find and print capital city in province
                    case 4:
                        PrintHeader("CAPITAL CITY", _currentFileType, wide: false);
                        Console.Write("\nEnter 2-letter province abbreviation: ");
                        _stats!.ReportCapital(Console.ReadLine() ?? "");
                        Pause();
                        break;

                    //Asks for user input for province information and calls stats function to find and print province population
                    case 5:
                        PrintHeader("PROVINCE POPULATION", _currentFileType, wide: true);
                        Console.Write("\nEnter 2-letter province abbreviation: ");
                        _stats!.ReportProvincialPopulation(Console.ReadLine() ?? "");
                        Pause();
                        break;
                }
            }
        }

        /// <summary>
        /// Prints general option and takes in user choice, loops to keep user in this screen when exited from specific
        /// selection. 
        /// </summary>
        private static void GeneralOptionsLoop()
        {
            while (true)
            {
                PrintHeader(pageTitle: "", dataFormat: _currentFileType, wide: false);

                Console.WriteLine("General Options...\n");
                Console.WriteLine("1. Cities by Location");
                Console.WriteLine("2. Back to Main Options\n");

                //Calls function to read int, handles out of range and other validations
                int choice = ReadIntInRange("Enter your selection: ", 1, 2);

                //Exits loop and goes back to main selection page
                if (choice == 2) 
                    return;

                // Cities by Location
                PrintHeader("CITIES BY LOCATION", _currentFileType, wide: true);

                Console.WriteLine();
                Console.WriteLine("1. North Of");
                Console.WriteLine("2. South Of");
                Console.WriteLine("3. West Of");
                Console.WriteLine("4. East Of\n");

                //Calls function to read int, handles out of range and other validations
                int directionNum = ReadIntInRange("Enter a direction as a number: ", 1, 4);

                //assigns user input to enum of LocationDirection
                LocationDirection direction;
                switch (directionNum)
                {
                    case 1:
                        direction = LocationDirection.North_Of;
                        break;
                    case 2:
                        direction = LocationDirection.South_Of;
                        break;
                    case 3:
                        direction = LocationDirection.West_Of;
                        break;
                    case 4:
                        direction = LocationDirection.East_Of;
                        break;
                    default:
                        direction = LocationDirection.North_Of;
                        break;
                }

                //Checks whether to prompt user for latitude or longititude based on their input on direction
                bool isLat = (direction == LocationDirection.North_Of || direction == LocationDirection.South_Of);
                Console.Write(isLat ? "Enter a latitude: " : "Enter a longitude: ");
                double value = ReadDouble();

                //Calls and prints stats function to find cities by location
                Console.WriteLine();
                _stats!.ReportCitiesByLocation(direction, value);
                Pause();
            }
        }

        /// <summary>
        /// Event handler to print out that the population has changed 
        /// </summary>
        /// <param name="source"></param>
        /// <param name="args"></param>
        private static void Stats_PopulationChanged(object source, PopulationChangeEvent args)
        {
            Console.WriteLine(args.Message);
        }

        /// <summary>
        /// Prints page header to stay consistent across all options
        /// </summary>
        /// <param name="pageTitle"></param>
        /// <param name="dataFormat"></param>
        /// <param name="wide"></param>
        private static void PrintHeader(string pageTitle, string dataFormat, bool wide)
        {
            //Clear screen
            Console.Clear();

            //sets width
            int width = wide ? 88 : 82;

            // line 1
            if (string.IsNullOrWhiteSpace(pageTitle))
            {
                //No page title
                string left = _appTitle;
                string right = $"Data Format: {dataFormat}";
                Console.WriteLine(left.PadRight(width - right.Length) + right);
                Console.WriteLine(new string('-', width));
            }
            else
            {
                //Page title centered-ish between app name and data format
                string left = _appTitle;
                string mid = pageTitle;
                string right = $"Data Format: {dataFormat}";

                //Build with spacing, then trim/pad to width
                string line = $"{left}   {mid}   {right}";
                if (line.Length > width) line = line[..width];
                Console.WriteLine(line);
                Console.WriteLine(new string('-', width));
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Prints press any key to continue to pause the screen before moving on to next screen 
        /// </summary>
        private static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }

        /// <summary>
        /// Validates and reads int from input, making sure it is within range 
        /// </summary>
        /// <param name="prompt"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(s, out int n) && n >= min && n <= max)
                    return n;

                Console.WriteLine("Invalid selection.\n");
            }
        }

        /// <summary>
        /// Reads double from the user input
        /// </summary>
        /// <returns></returns>
        private static double ReadDouble()
        {
            while (true)
            {
                string s = (Console.ReadLine() ?? "").Trim();
                if (double.TryParse(s, out double d))
                    return d;

                Console.Write("Invalid numeric value. Try again: ");
            }
        }
    }
}
