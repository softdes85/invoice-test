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

        public InvoiceService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedResult<InvoiceDto>> GetInvoicesAsync(InvoiceSearchRequest request)
        {
            var queryString = $"?page={request.Page}&pageSize={request.PageSize}";
            if (!string.IsNullOrEmpty(request.SearchTerm))
                queryString += $"&searchTerm={Uri.EscapeDataString(request.SearchTerm)}";
            if (request.StartDate.HasValue)
                queryString += $"&startDate={request.StartDate.Value:O}";
            if (request.EndDate.HasValue)
                queryString += $"&endDate={request.EndDate.Value:O}";

            return await _httpClient.GetFromJsonAsync<PagedResult<InvoiceDto>>($"api/invoices{queryString}") ?? new PagedResult<InvoiceDto>();
        }

        public async Task<InvoiceDto?> GetInvoiceByIdAsync(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<InvoiceDto>($"api/invoices/{id}");
        }

        public async Task<InvoiceDto?> CreateInvoiceAsync(CreateInvoiceDto invoice)
        {
            var response = await _httpClient.PostAsJsonAsync("api/invoices", invoice);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<InvoiceDto>();
            }
            return null;
        }

        public async Task UpdateInvoiceAsync(Guid id, UpdateInvoiceDto invoice)
        {
            await _httpClient.PutAsJsonAsync($"api/invoices/{id}", invoice);
        }

        public async Task DeleteInvoiceAsync(Guid id)
        {
            await _httpClient.DeleteAsync($"api/invoices/{id}");
        }
    }
}
