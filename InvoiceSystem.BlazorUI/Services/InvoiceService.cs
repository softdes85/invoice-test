using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using InvoiceSystem.Core.DTOs;
using InvoiceSystem.Core.Common;

namespace InvoiceSystem.BlazorUI.Services
{
    public class InvoiceService
    {
        private readonly HttpClient _httpClient;
        private readonly TokenProvider _tokenProvider;

        public InvoiceService(HttpClient httpClient, TokenProvider tokenProvider)
        {
            _httpClient = httpClient;
            _tokenProvider = tokenProvider;
        }

        private void AddAuthHeader()
        {
            var token = _tokenProvider.AccessToken;
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(InvoiceSearchRequest request)
        {
            AddAuthHeader();
            var queryString = $"?page={request.Page}&pageSize={request.PageSize}";

            if (!string.IsNullOrEmpty(request.SearchTerm))
                queryString += $"&searchTerm={request.SearchTerm}";
            
            if (request.StartDate.HasValue)
                queryString += $"&startDate={request.StartDate.Value.Date}";
            
            if (request.EndDate.HasValue)
                queryString += $"&endDate={request.EndDate.Value.Date}";

            return await _httpClient.GetFromJsonAsync<PagedResult<InvoiceDto>>($"api/invoices{queryString}") ?? new PagedResult<InvoiceDto>();
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id)
        {
            AddAuthHeader();
            return await _httpClient.GetFromJsonAsync<InvoiceDto>($"api/invoices/{id}");
        }

        public async Task<InvoiceDto?> CreateInvoiceAsync(CreateInvoiceDto invoice)
        {
            AddAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("api/invoices", invoice);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<InvoiceDto>();
            }
            return null;
        }

        public async Task UpdateInvoiceAsync(Guid id, UpdateInvoiceDto invoice)
        {
            AddAuthHeader();
            await _httpClient.PutAsJsonAsync($"api/invoices/{id}", invoice);
        }

        public async Task DeleteInvoiceAsync(Guid id)
        {
            AddAuthHeader();
            await _httpClient.DeleteAsync($"api/invoices/{id}");
        }
    }
}
