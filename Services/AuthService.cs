// using MeetingPlusAPI.DTOs;
// using System.Threading.Tasks;

// namespace MeetingPlusAPI.Services
// {
//     public class AuthService : IAuthService
//     {
//         // Aqui você vai injetar, por exemplo, o DbContext ou repositório, 
//         // mas vamos deixar básico para exemplo

//         public async Task<AuthResult> RegisterAsync(AdminRegisterDto registerDto)
//         {
//             // Aqui a lógica para registrar o admin no banco de dados
//             // Exemplo simplificado (você vai precisar validar, salvar, etc)
//             return await Task.FromResult(new AuthResult
//             {
//                 Success = true,
//                 Message = "Admin registrado com sucesso!",
//                 Token = null
//             });
//         }

//         public async Task<AuthResult> LoginAsync(AdminLoginDto loginDto)
//         {
//             // Aqui a lógica para validar o usuário e gerar token
//             bool isValidUser = await ValidateUserAsync(loginDto);

//             if (!isValidUser)
//             {
//                 return new AuthResult
//                 {
//                     Success = false,
//                     Message = "Login inválido",
//                     Token = null
//                 };
//             }

//             var token = await GenerateTokenAsync(loginDto);

//             return new AuthResult
//             {
//                 Success = true,
//                 Message = "Login realizado com sucesso",
//                 Token = token
//             };
//         }

//         public Task<string> GenerateTokenAsync(AdminLoginDto loginDto)
//         {
//             // Geração de token JWT simplificada
//             // Você vai implementar conforme sua necessidade
//             return Task.FromResult("token-exemplo");
//         }

//         public Task<bool> ValidateUserAsync(AdminLoginDto loginDto)
//         {
//             // Aqui você valida o usuário, consultando banco, por exemplo
//             // Exemplo: sempre válido (apenas para demonstração)
//             return Task.FromResult(true);
//         }
//     }
// }

using MeetingPlusAPI.Data;
using MeetingPlusAPI.DTOs;
using MeetingPlusAPI.Models; // onde está a classe Admin
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace MeetingPlusAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AuthResult> RegisterAsync(AdminRegisterDto registerDto)
        {
            // Verifica se já existe o email cadastrado
            var existingAdmin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == registerDto.Email);

            if (existingAdmin != null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Email já cadastrado",
                    Token = null
                };
            }

            // Cria o Admin e salva no banco
            var admin = new Admin
            {
                Email = registerDto.Email,
                PasswordHash = HashPassword(registerDto.Password)
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            return new AuthResult
            {
                Success = true,
                Message = "Admin registrado com sucesso!",
                Token = null
            };
        }

        public async Task<AuthResult> LoginAsync(AdminLoginDto loginDto)
        {
            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == loginDto.Email);

            if (admin == null || admin.PasswordHash != HashPassword(loginDto.Password))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Email ou senha incorretos",
                    Token = null
                };
            }

            var token = await GenerateTokenAsync(loginDto);

            return new AuthResult
            {
                Success = true,
                Message = "Login realizado com sucesso",
                Token = token
            };
        }

        public Task<string> GenerateTokenAsync(AdminLoginDto loginDto)
        {
            // Implementar geração de token JWT aqui
            return Task.FromResult("token-exemplo");
        }

        public Task<bool> ValidateUserAsync(AdminLoginDto loginDto)
        {
            // Não precisa mais, porque a validação está no LoginAsync
            throw new NotImplementedException();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
