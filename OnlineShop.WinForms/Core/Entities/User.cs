using System.ComponentModel.DataAnnotations;
using OnlineShop.WinForms.Application.Services;
using OnlineShop.WinForms.Core.Abstractions;

namespace OnlineShop.WinForms.Core.Entities;

public sealed class User : EntityBase
{
    private readonly List<Order> _orders = [];

    [EmailAddress]
    public string Email { get; private set; }

    [MaxLength(50)]
    public string FullName { get; private set; }

    [MaxLength(255)]
    public string PasswordHash { get; private set; }

    public IReadOnlyCollection<Order> Orders => [.. _orders];

    private User() { }

    public static User? Create(string email, string fullName, string password, PasswordHasher passwordHasher)
    {
        if (!IsEmailValid(email))
        {
            return null;
        }

        string passwordHash = passwordHasher.Hash(password);

        var user = new User
        {
            Email = email,
            FullName = fullName,
            PasswordHash = passwordHash
        };

        return user;
    }

    public static bool IsFullNameValid(string fullName)
    {
        return !string.IsNullOrWhiteSpace(fullName);
    }

    public static bool IsEmailValid(string email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains('@');
    }

    public static bool IsPasswordValid(string password)
    {
        return !string.IsNullOrWhiteSpace(password);
    }

    public void AddOrder(Order order)
    {
        if (order is null)
        {
            return;
        }

        _orders.Add(order);
    }

    public bool ChangeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return false;
        }

        Email = email;

        return true;
    }

    public bool ChangeFullName(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return false;
        }

        int wordCount = fullName.Split(' ').Length;

        if (wordCount < 2)
        {
            return false;
        }

        FullName = fullName;

        return true;
    }

    public bool ChangePassword(string oldPassword, string password, PasswordHasher passwordHasher)
    {
        if (!passwordHasher.Verify(oldPassword, PasswordHash))
        {
            return false;
        }

        if (passwordHasher.Verify(password, PasswordHash))
        {
            return false;
        }

        string passwordHash = passwordHasher.Hash(password);

        PasswordHash = passwordHash;

        return true;
    }
}
