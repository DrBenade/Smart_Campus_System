using System;
using System.IO;
using System.Text.Json;
namespace SmartCampusSystem_PR281_Group_S_PM_C
{
    // Saves the campus state as a readable JSON file.
    public class JsonSystemStateStorage : ISystemStateStorage
    {
        private readonly JsonSerializerOptions options;

        public JsonSystemStateStorage()
        {
            options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };
        }

        public void Save(CampusSystemState state, string filePath)
        {
            if (state == null)
            {
                throw new ArgumentNullException("state");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("A save file path is required.", "filePath");
            }

            try
            {
                string json = JsonSerializer.Serialize(state, options);
                File.WriteAllText(filePath, json);
            }
            catch (IOException ex)
            {
                throw new InvalidSaveFileException("The system state could not be saved.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidSaveFileException("The program does not have permission to save the file.", ex);
            }
        }

        public CampusSystemState Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("A save file path is required.", "filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new InvalidSaveFileException("No saved system state was found.");
            }

            try
            {
                string json = File.ReadAllText(filePath);
                CampusSystemState state = JsonSerializer.Deserialize<CampusSystemState>(json, options);

                if (state == null || state.Facilities == null)
                {
                    throw new InvalidSaveFileException("The save file does not contain a valid campus state.");
                }

                return state;
            }
            catch (JsonException ex)
            {
                throw new InvalidSaveFileException("The save file is not valid JSON.", ex);
            }
            catch (IOException ex)
            {
                throw new InvalidSaveFileException("The saved state could not be read.", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new InvalidSaveFileException("The program does not have permission to read the save file.", ex);
            }
        }
    }
}

