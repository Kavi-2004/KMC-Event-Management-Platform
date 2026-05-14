using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using _129_14_KMC.API.Models;

namespace _129_14_KMC.Client.Services
{
    public class EventService
    {
        private readonly string BaseUrl = "https://localhost:44308/";

        private HttpClient GetClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
      

            var client = new HttpClient(handler);
            client.BaseAddress = new Uri(BaseUrl);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            client.Timeout = TimeSpan.FromSeconds(30);
            return client;
        }



        public async Task<List<Event>> GetAllEventsAsync()
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync("api/Events");
                    if (response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsAsync<List<Event>>();
                    }
                    return new List<Event>();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("API Error: " + ex.Message);
                    return new List<Event>();
                }
            }
        }

        public async Task<Event> GetEventByIdAsync(int id)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync($"api/Events/{id}");
                    return response.IsSuccessStatusCode ? await response.Content.ReadAsAsync<Event>() : null;
                }
                catch { return null; }
            }
        }

        public async Task<bool> CreateEventAsync(Event evnt)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync("api/Events", evnt);
                    return response.IsSuccessStatusCode;
                }
                catch { return false; }
            }
        }

 

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync("api/Category");
                    if (response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadAsAsync<List<Category>>();
                    }
                    return new List<Category>();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Category API Error: " + ex.Message);
                    return new List<Category>();
                }
            }
        }

    

        public async Task<bool> RegisterForEventAsync(Registration registration)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PostAsJsonAsync("api/registration", registration);
                    return response.IsSuccessStatusCode;
                }
                catch { return false; }
            }
        }

 
        public async Task<int> GetRegistrationCountAsync(int eventId)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync($"api/registration/count/{eventId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsAsync<dynamic>();
                        return (int)result.CurrentCount;
                    }
                    return 0;
                }
                catch
                {
                    return 0;
                }
            }
        }

   

        public async Task<bool> UpdateEventAsync(int id, Event evnt)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.PutAsJsonAsync($"api/Events/{id}", evnt);
                    return response.IsSuccessStatusCode;
                }
                catch { return false; }
            }
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            using (var client = GetClient())
            {
                try
                {
                    HttpResponseMessage response = await client.DeleteAsync($"api/Events/{id}");
                    return response.IsSuccessStatusCode;
                }
                catch { return false; }
            }
        }
    }
}