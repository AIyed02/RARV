using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class WeatherDisplay : MonoBehaviour
{
    [SerializeField] private string apiKey = "TA_CLE_API";
    [SerializeField] private string city = "Paris";
    [SerializeField] private TMP_Text weatherText;

    void Start()
    {
        StartCoroutine(GetWeather());
    }

    IEnumerator GetWeather()
    {
        string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric&lang=fr";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                var json = request.downloadHandler.text;
                var data = JsonUtility.FromJson<WeatherData>(json);
                weatherText.text = $"{city}\n{data.main.temp}°C\n{data.weather[0].description}";
            }
            else
            {
                weatherText.text = "Météo indisponible";
            }
        }
    }

    [System.Serializable]
    public class WeatherData
    {
        public Main main;
        public Weather[] weather;

        [System.Serializable]
        public class Main { public float temp; }

        [System.Serializable]
        public class Weather { public string description; }
    }
}