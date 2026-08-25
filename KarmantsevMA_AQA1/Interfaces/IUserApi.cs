using System;
using System.Collections.Generic;
using System.Text;
using KarmantsevMA_AQA1.DTO.FirstTestDTO;
using Refit;

namespace KarmantsevMA_AQA1.Interfaces
{
    [Headers("x-api-key: free_user_3Hs5JTsQtwF1i2eTgfrEsYPTo3z")]
    public interface IUserApi
    {
        [Get("/users/{id}")]
        Task<ApiResponse<UserResponseDTO>> GetUserAsync(int id);

        [Post("/users")]
        Task<ApiResponse<CreateUserResponseDTO>> CreateUserAsync([Body] CreateUserRequestDTO request);

        [Put("/users/{id}")]
        Task<ApiResponse<CreateUserResponseDTO>> UpdateUserAsync(int id, [Body] CreateUserRequestDTO request);

        [Delete("/users/{id}")]
        Task<ApiResponse<string>> DeleteUserAsync(int id);
    }
}
