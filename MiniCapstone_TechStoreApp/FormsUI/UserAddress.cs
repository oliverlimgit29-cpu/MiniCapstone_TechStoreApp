using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MiniCapstone_TechStoreApp.FormsUI
{
    public partial class UserAddress : Form
    {
        // Region -> (Province -> List of Cities/Municipalities)
        private readonly Dictionary<string, Dictionary<string, List<string>>> _locationMap =
            new Dictionary<string, Dictionary<string, List<string>>>(StringComparer.OrdinalIgnoreCase);

        private bool _isPopulatingLocations;

        // ---> Values returned to whichever form opens UserAddress
        public string SelectedRegion => cbRegion.SelectedItem?.ToString() ?? string.Empty;
        public string SelectedProvince => cbProvince.SelectedItem?.ToString() ?? string.Empty;
        public string SelectedCity => cbCity.SelectedItem?.ToString() ?? string.Empty;
        public string Barangay => txtBarangay.Text.Trim();

        public string FormattedAddress
        {
            get
            {
                List<string> parts = new List<string>();

                if (!string.IsNullOrWhiteSpace(Barangay))
                {
                    parts.Add($"Brgy. {Barangay}");
                }
                if (!string.IsNullOrWhiteSpace(SelectedCity))
                {
                    parts.Add(SelectedCity);
                }
                if (!string.IsNullOrWhiteSpace(SelectedProvince))
                {
                    parts.Add(SelectedProvince);
                }
                if (!string.IsNullOrWhiteSpace(SelectedRegion))
                {
                    parts.Add(SelectedRegion);
                }

                return string.Join(", ", parts);
            }
        }

        public UserAddress()
        {
            InitializeComponent();
            InitializeLocationData();
            WireUpEvents();
            PopulateRegions();
        }

        private void WireUpEvents()
        {
            cbRegion.SelectedIndexChanged += cbRegion_SelectedIndexChanged;
            cbProvince.SelectedIndexChanged += cbProvince_SelectedIndexChanged;
            btnSaveAddress.Click += btnConfirmSelection_Click;
        }

        private void InitializeLocationData()
        {
            _locationMap["NCR (National Capital Region)"] = new Dictionary<string, List<string>>
            {
                { "Metro Manila", new List<string> { "Caloocan", "Las Piñas", "Makati", "Malabon", "Mandaluyong", "Manila", "Marikina", "Muntinlupa", "Navotas", "Parañaque", "Pasay", "Pasig", "Quezon City", "San Juan", "Taguig", "Valenzuela", "Pateros" } }
            };

            _locationMap["CAR (Cordillera Administrative Region)"] = new Dictionary<string, List<string>>
            {
                { "Abra", new List<string> { "Bangued", "Dolores", "La Paz", "Tayum" } },
                { "Apayao", new List<string> { "Kabugao", "Luna", "Pudtol", "Santa Marcela" } },
                { "Benguet", new List<string> { "Baguio City", "La Trinidad", "Itogon", "Tuba", "Mankayan" } },
                { "Ifugao", new List<string> { "Lagawe", "Kiangan", "Banaue", "Lamut" } },
                { "Kalinga", new List<string> { "Tabuk City", "Rizal", "Pinukpuk", "Tanudan" } },
                { "Mountain Province", new List<string> { "Bontoc", "Bauko", "Sabangan", "Sagada" } }
            };

            _locationMap["Region I (Ilocos Region)"] = new Dictionary<string, List<string>>
            {
                { "Ilocos Norte", new List<string> { "Laoag City", "Batac City", "San Nicolas", "Dingras", "Bacarra" } },
                { "Ilocos Sur", new List<string> { "Vigan City", "Candon City", "Narvacan", "Santa Maria", "Caoayan" } },
                { "La Union", new List<string> { "San Fernando City", "Bauang", "Agoo", "Naguilian", "Aringay" } },
                { "Pangasinan", new List<string> { "Dagupan City", "San Carlos City", "Urdaneta City", "Alaminos City", "Lingayen", "Rosales" } }
            };

            _locationMap["Region II (Cagayan Valley)"] = new Dictionary<string, List<string>>
            {
                { "Batanes", new List<string> { "Basco", "Itbayat", "Ivana", "Mahatao" } },
                { "Cagayan", new List<string> { "Tuguegarao City", "Aparri", "Santa Ana", "Gonzaga", "Lal-lo" } },
                { "Isabela", new List<string> { "Ilagan City", "Santiago City", "Cauayan City", "Alicia", "Roxas" } },
                { "Nueva Vizcaya", new List<string> { "Bayombong", "Solano", "Bambang", "Kayapa" } },
                { "Quirino", new List<string> { "Cabarroguis", "Diffun", "Maddela", "Saguday" } }
            };

            _locationMap["Region III (Central Luzon)"] = new Dictionary<string, List<string>>
            {
                { "Aurora", new List<string> { "Baler", "Maria Aurora", "Dipaculao", "Casiguran" } },
                { "Bataan", new List<string> { "Balanga City", "Mariveles", "Limay", "Orani", "Dinalupihan" } },
                { "Bulacan", new List<string> { "City of San Jose del Monte", "Malolos City", "Meycauayan City", "Marilao", "Bocaue", "Santa Maria", "Baliwag", "Plaridel", "Guiguinto" } },
                { "Nueva Ecija", new List<string> { "Cabanatuan City", "Gapan City", "San Jose City", "Palayan City", "Talavera", "Guimba" } },
                { "Pampanga", new List<string> { "City of San Fernando", "Angeles City", "Mabalacat City", "Guagua", "Lubao", "Mexico", "Apalit" } },
                { "Tarlac", new List<string> { "Tarlac City", "Concepcion", "Capas", "Gerona", "Paniqui" } },
                { "Zambales", new List<string> { "Olongapo City", "Iba", "Subic", "San Marcelino", "Castillejos" } }
            };

            _locationMap["Region IV-A (CALABARZON)"] = new Dictionary<string, List<string>>
            {
                { "Batangas", new List<string> { "Batangas City", "Lipa City", "Tanauan City", "Santo Tomas", "Nasugbu", "Lemery" } },
                { "Cavite", new List<string> { "Bacoor", "Imus", "Dasmariñas", "General Trias", "Tagaytay City", "Trece Martires City", "Silang", "Kawit" } },
                { "Laguna", new List<string> { "Calamba City", "Santa Rosa City", "Biñan City", "San Pedro City", "Cabuyao City", "Los Baños", "Santa Cruz" } },
                { "Quezon", new List<string> { "Lucena City", "Tayabas City", "Sariaya", "Candelaria", "Gumaca", "Tiaong" } },
                { "Rizal", new List<string> { "Antipolo City", "Cainta", "Taytay", "Binangonan", "Rodriguez", "San Mateo", "Angono" } }
            };

            _locationMap["Region IV-B (MIMAROPA)"] = new Dictionary<string, List<string>>
            {
                { "Marinduque", new List<string> { "Boac", "Santa Cruz", "Mogpog", "Gasan" } },
                { "Occidental Mindoro", new List<string> { "Mamburao", "San Jose", "Sablayan", "Paluan" } },
                { "Oriental Mindoro", new List<string> { "Calapan City", "Pinamalayan", "Roxas", "Puerto Galera", "Naujan" } },
                { "Palawan", new List<string> { "Puerto Princesa City", "El Nido", "Coron", "Brooke's Point", "Narra" } },
                { "Romblon", new List<string> { "Romblon", "Odiongan", "San Agustin", "Looc" } }
            };

            _locationMap["Region V (Bicol Region)"] = new Dictionary<string, List<string>>
            {
                { "Albay", new List<string> { "Legazpi City", "Ligao City", "Tabaco City", "Daraga", "Camalig" } },
                { "Camarines Norte", new List<string> { "Daet", "Labo", "Jose Panganiban", "Talisay" } },
                { "Camarines Sur", new List<string> { "Naga City", "Iriga City", "Pili", "Libmanan", "Calabanga" } },
                { "Catanduanes", new List<string> { "Virac", "San Andres", "Bato", "Caramoran" } },
                { "Masbate", new List<string> { "Masbate City", "Aroroy", "Mandaon", "Milagros" } },
                { "Sorsogon", new List<string> { "Sorsogon City", "Bulan", "Gubat", "Irosin" } }
            };

            _locationMap["Region VI (Western Visayas)"] = new Dictionary<string, List<string>>
            {
                { "Aklan", new List<string> { "Kalibo", "Malay (Boracay)", "Numancia", "New Washington" } },
                { "Antique", new List<string> { "San Jose de Buenavista", "Sibalom", "Culasi", "Hamtic" } },
                { "Capiz", new List<string> { "Roxas City", "Panay", "Pontevedra", "Dao" } },
                { "Guimaras", new List<string> { "Jordan", "Buenavista", "Nueva Valencia" } },
                { "Iloilo", new List<string> { "Iloilo City", "Passi City", "Oton", "Santa Barbara", "Pototan", "Miagao" } },
                { "Negros Occidental", new List<string> { "Bacolod City", "Silay City", "Talisay City", "Kabankalan City", "San Carlos City", "Himamaylan City" } }
            };

            _locationMap["Region VII (Central Visayas)"] = new Dictionary<string, List<string>>
            {
                { "Bohol", new List<string> { "Tagbilaran City", "Panglao", "Tubigon", "Talibon", "Carmen" } },
                { "Cebu", new List<string> { "Cebu City", "Lapu-Lapu City", "Mandaue City", "Talisay City", "Toledo City", "Danao City", "Consolacion", "Liloan" } },
                { "Negros Oriental", new List<string> { "Dumaguete City", "Bayawan City", "Tanjay City", "Guihulngan City", "Sibulan" } },
                { "Siquijor", new List<string> { "Siquijor", "Larena", "Lazi", "Maria" } }
            };

            _locationMap["Region VIII (Eastern Visayas)"] = new Dictionary<string, List<string>>
            {
                { "Biliran", new List<string> { "Naval", "Caibiran", "Biliran", "Kawayan" } },
                { "Eastern Samar", new List<string> { "Borongan City", "Guiuan", "Dolores", "Oras" } },
                { "Leyte", new List<string> { "Tacloban City", "Ormoc City", "Baybay City", "Palo", "Abuyog" } },
                { "Northern Samar", new List<string> { "Catarman", "Allen", "Laoang", "Bobon" } },
                { "Samar", new List<string> { "Catbalogan City", "Calbayog City", "Basey", "Paranas" } },
                { "Southern Leyte", new List<string> { "Maasin City", "Sogod", "Hinunangan", "Saint Bernard" } }
            };

            _locationMap["Region IX (Zamboanga Peninsula)"] = new Dictionary<string, List<string>>
            {
                { "Zamboanga del Norte", new List<string> { "Dipolog City", "Dapitan City", "Sindangan", "Liloy" } },
                { "Zamboanga del Sur", new List<string> { "Zamboanga City", "Pagadian City", "Aurora", "Molave" } },
                { "Zamboanga Sibugay", new List<string> { "Ipil", "Kabasalan", "Naga", "Titay" } }
            };

            _locationMap["Region X (Northern Mindanao)"] = new Dictionary<string, List<string>>
            {
                { "Bukidnon", new List<string> { "Malaybalay City", "Valencia City", "Manolo Fortich", "Maramag", "Quezon" } },
                { "Camiguin", new List<string> { "Mambajao", "Catarman", "Mahinog", "Sagay" } },
                { "Lanao del Norte", new List<string> { "Iligan City", "Tubod", "Bacolod", "Kapatagan" } },
                { "Misamis Occidental", new List<string> { "Oroquieta City", "Ozamiz City", "Tangub City", "Clarin" } },
                { "Misamis Oriental", new List<string> { "Cagayan de Oro City", "Gingoog City", "El Salvador City", "Tagoloan", "Villanueva" } }
            };

            _locationMap["Region XI (Davao Region)"] = new Dictionary<string, List<string>>
            {
                { "Davao de Oro", new List<string> { "Nabunturan", "Monkayo", "Compostela", "Maco" } },
                { "Davao del Norte", new List<string> { "Tagum City", "Panabo City", "Samal City", "Carmen" } },
                { "Davao del Sur", new List<string> { "Davao City", "Digos City", "Santa Cruz", "Bansalan" } },
                { "Davao Occidental", new List<string> { "Malita", "Santa Maria", "Don Marcelino", "Jose Abad Santos" } },
                { "Davao Oriental", new List<string> { "Mati City", "Lupon", "Cateel", "Baganga" } }
            };

            _locationMap["Region XII (SOCCSKSARGEN)"] = new Dictionary<string, List<string>>
            {
                { "Cotabato", new List<string> { "Kidapawan City", "Midsayap", "Kabacan", "Matalam" } },
                { "Sarangani", new List<string> { "Alabel", "Glan", "Malapatan", "Maitum" } },
                { "South Cotabato", new List<string> { "Koronadal City", "General Santos City", "Polomolok", "Tupi", "Surallah" } },
                { "Sultan Kudarat", new List<string> { "Tacurong City", "Isulan", "Esperanza", "Lebak" } }
            };

            _locationMap["Region XIII (Caraga)"] = new Dictionary<string, List<string>>
            {
                { "Agusan del Norte", new List<string> { "Butuan City", "Cabadbaran City", "Nasipit", "Buenavista" } },
                { "Agusan del Sur", new List<string> { "Bayugan City", "Prosperidad", "San Francisco", "Trento" } },
                { "Dinagat Islands", new List<string> { "San Jose", "Tubajon", "Dinagat", "Loreto" } },
                { "Surigao del Norte", new List<string> { "Surigao City", "Dapa", "Gigaquit", "Claver" } },
                { "Surigao del Sur", new List<string> { "Tandag City", "Bislig City", "Lianga", "Hinatuan" } }
            };

            _locationMap["BARMM (Bangsamoro Autonomous Region in Muslim Mindanao)"] = new Dictionary<string, List<string>>
            {
                { "Basilan", new List<string> { "Isabela City", "Lamitan City", "Maluso", "Tipo-Tipo" } },
                { "Lanao del Sur", new List<string> { "Marawi City", "Wao", "Malabang", "Balabagan" } },
                { "Maguindanao del Norte", new List<string> { "Cotabato City", "Datu Odin Sinsuat", "Sultan Kudarat", "Parang" } },
                { "Maguindanao del Sur", new List<string> { "Buluan", "Shariff Aguak", "Datu Paglas", "Ampatuan" } },
                { "Sulu", new List<string> { "Jolo", "Indanan", "Patikul", "Siasi" } },
                { "Tawi-Tawi", new List<string> { "Bongao", "Panglima Sugala", "Mapun", "Sitangkai" } }
            };
        }

        private void BindComboBox(ComboBox comboBox, IEnumerable<string> items)
        {
            comboBox.Items.Clear();
            if (items != null)
            {
                foreach (string item in items)
                {
                    comboBox.Items.Add(item);
                }
            }

            if (comboBox.Items.Count > 0)
            {
                comboBox.SelectedIndex = 0;
            }
        }

        private void PopulateRegions()
        {
            _isPopulatingLocations = true;
            try
            {
                BindComboBox(cbRegion, _locationMap.Keys);
            }
            finally
            {
                _isPopulatingLocations = false;
            }

            PopulateProvincesForSelectedRegion();
        }

        private void cbRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isPopulatingLocations)
            {
                return;
            }

            PopulateProvincesForSelectedRegion();
        }

        private void PopulateProvincesForSelectedRegion()
        {
            _isPopulatingLocations = true;
            try
            {
                IEnumerable<string> provinces =
                    !string.IsNullOrWhiteSpace(SelectedRegion) &&
                    _locationMap.TryGetValue(SelectedRegion, out Dictionary<string, List<string>> provMap)
                        ? provMap.Keys
                        : Enumerable.Empty<string>();

                BindComboBox(cbProvince, provinces);
            }
            finally
            {
                _isPopulatingLocations = false;
            }

            PopulateCitiesForSelectedProvince();
        }

        private void cbProvince_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isPopulatingLocations)
            {
                return;
            }

            PopulateCitiesForSelectedProvince();
        }

        private void PopulateCitiesForSelectedProvince()
        {
            IEnumerable<string> cities =
                !string.IsNullOrWhiteSpace(SelectedRegion) &&
                !string.IsNullOrWhiteSpace(SelectedProvince) &&
                _locationMap.TryGetValue(SelectedRegion, out Dictionary<string, List<string>> provMap) &&
                provMap.TryGetValue(SelectedProvince, out List<string> cityList)
                    ? cityList
                    : Enumerable.Empty<string>();

            BindComboBox(cbCity, cities);
        }

        private void btnConfirmSelection_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SelectedRegion) ||
                string.IsNullOrWhiteSpace(SelectedProvince) ||
                string.IsNullOrWhiteSpace(SelectedCity) ||
                string.IsNullOrWhiteSpace(Barangay))
            {
                MessageBox.Show(
                    "Please select a Region, Province, and City, and enter a Barangay.",
                    "Incomplete Address",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Does not write to the database; returns values to the caller via ShowDialog()
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}