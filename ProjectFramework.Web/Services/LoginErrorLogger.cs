using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace ProjectFramework.Web.Services
{
    public class LoginErrorLogger
    {
        private readonly ILogger<LoginErrorLogger> _logger;
        private static readonly Dictionary<string, string> ErrorCategories = new Dictionary<string, string>
        {
            { "DatabaseConnection", "Database connection issues" },
            { "UserNotFound", "User authentication problems" },
            { "PasswordMismatch", "Password validation issues" },
            { "EncryptionError", "Password encryption/decryption problems" },
            { "ValidationError", "Input validation issues" },
            { "SystemError", "System-level errors" }
        };

        public LoginErrorLogger(ILogger<LoginErrorLogger> logger)
        {
            _logger = logger;
        }

        public void LogLoginAttempt(string username, bool success, string details = "")
        {
            if (success)
            {
                _logger.LogInformation("SUCCESS: Login attempt for user '{Username}' succeeded", username);
            }
            else
            {
                _logger.LogWarning("FAILED: Login attempt for user '{Username}' failed. Details: {Details}", username, details);
            }
        }

        public void LogDatabaseError(string operation, Exception ex, string additionalInfo = "")
        {
            _logger.LogError(ex, "DATABASE ERROR in {Operation}: {Message}. Additional Info: {AdditionalInfo}", 
                operation, ex.Message, additionalInfo);
        }

        public void LogAuthenticationError(string username, string errorType, string details)
        {
            string category = GetErrorCategory(errorType);
            _logger.LogWarning("AUTHENTICATION ERROR for user '{Username}': {Category} - {Details}", 
                username, category, details);
        }

        public void LogSystemError(string operation, Exception ex)
        {
            _logger.LogError(ex, "SYSTEM ERROR in {Operation}: {Message}", operation, ex.Message);
        }

        private string GetErrorCategory(string errorType)
        {
            return ErrorCategories.TryGetValue(errorType, out string category) ? category : "Unknown Error";
        }

        public string GetUserFriendlyErrorMessage(string errorType, string details)
        {
            switch (errorType)
            {
                case "DatabaseConnection":
                    return $"Database connection error: {details}. Please try again later or contact support.";
                
                case "UserNotFound":
                    return $"User not found: {details}. Please check your username/email and try again.";
                
                case "PasswordMismatch":
                    return $"Invalid password: {details}. Please check your password and try again.";
                
                case "EncryptionError":
                    return $"System error during authentication: {details}. Please contact support.";
                
                case "ValidationError":
                    return $"Input validation error: {details}. Please check your input and try again.";
                
                case "SystemError":
                    return $"System error: {details}. Please try again later or contact support.";
                
                default:
                    return $"Unexpected error: {details}. Please contact support.";
            }
        }
    }
}

