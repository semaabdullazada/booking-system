using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Helpers.Constants
{
    public class Messages
    {
        public const string BookingNotFound = "Booking not found.";
        public const string BookingCreated = "Booking created successfully.";
        public const string BookingUpdated = "Booking updated successfully.";
        public const string BookingDeleted = "Booking deleted successfully";
        public const string BookingAlreadyExists = "Booking already exists.";
        public const string BookingCreationFailed = "Booking creation failed.";
        public const string BookingUpdateFailed = "Booking update failed.";
        public const string BookingDeletionFailed = "Booking deletion failed.";
        public const string BookingRetrievalFailed = "Booking retrieval failed.";
        public const string BookingRetrievalSuccess = "Booking retrieved successfully.";
        public const string BookingRetrievalByTourIdFailed = "Booking retrieval by tour ID failed.";
        public const string BookingRetrievalByTourIdSuccess = "Booking retrieved by tour ID successfully.";
        public const string BookingRetrievalAllFailed = "Booking retrieval of all bookings failed.";
        public const string BookingRetrievalAllSuccess = "All bookings retrieved successfully.";
        public const string BookingRetrievalByIdFailed = "Booking retrieval by ID failed.";
        public const string BookingRetrievalByIdSuccess = "Booking retrieved by ID successfully.";
        public const string BookingRetrievalByUserIdFailed = "Booking retrieval by user ID failed.";
        public const string BookingRetrievalByUserIdSuccess = "Booking retrieved by user ID successfully.";
        public const string BookingRetrievalByDateFailed = "Booking retrieval by date failed.";
        public const string BookingRetrievalByDateSuccess = "Booking retrieved by date successfully.";
        public const string BookingRetrievalByStatusFailed = "Booking retrieval by status failed.";
        public const string BookingMinusError = "Booking seat count cannot be negative.";
        public const string BookingAlreadyCancelled = "Booking is already cancelled.";

        public const string TourNotFound = "Tour not found";
        public const string TourAlreadyExists = "A tour with this name already exists.";
        public const string SearchKeywordRequired = "Search keyword cannot be empty.";
        public const string DestinationRequired = "Destination keyword cannot be empty.";
        public const string UserNameIsNull = "Full name cannot be empty.";
        public const string IncorrectVersion = "Enter your data correct version.";
        public const string IncorrectVersionEmail = "Invalid email format.";
        public const string InValidFormat = "Invalid format";
        public const string EmailRequired = "Email cannot be empty.";


        public const string InCorrectPassword = "Incorrect password";
        public const string PasswordRequired = "Password cannot be empty.";
        public const string InvalidPassword = "Password must contain at least 8 characters, an uppercase letter, a lowercase letter, a number and a special character.";
        public const string ConfirmPasswordRequired = "Confirm password cannot be empty.";
        public const string PasswordMismatch = "Passwords do not match.";
        public const string EmailAlreadyExists = "Email is already exists";
        public const string InvalidLogin = "Invalid email or password.";
        public const string UserNotFound = "User not found";
        public const string InCorrectPass = "Incorrect password";

        public const string RegisterSuccess = "Registration successful.";
        public const string LoginSuccess = "Login successful.";
        public const string InputValidation = "Input cannot be empty";
        public const string InputValidationInt = "Invalid input. Please enter an integer.";
        public const string InputValidationDecimal = "Invalid input. Please enter an decimal.";
        public const string InputValidationDate = "Invalid input. Please enter a valid date in the format MM/dd/yyyy.";
        public const string InvalidInput = "Invalid input. Please enter a correct format";
        public const string InvalidSort = "Please enter valid number like 0 and 1";
        public const string NoChanges = "No changes here";
        public const string InvalidTourCapacity = "Invalid tour capacity. Please enter a value between 1 and 1000.";
        public const string EnterId = "Enter tour id: "; 
        public const string EnterName = "Enter tour name: ";
        public const string TourHasBookings = "Cannot delete a tour with bookings";
        public const string TourFullyBooked = "Tour is fully booked. No available seats.";
        public const string OperationCancelled = "Operation cancelled.";
        public const string EnterDestination = "Enter destination: ";
        public const string EnterDate = "Enter start date: ";
        public const string EnterPrice = "Enter price: ";
        public const string EnterCapacity = "Enter capacity: ";
        public const string Successfully = "Tour created successfully.";
        public const string Updated = "Tour updated successfully.";
        public const string Delete = "Tour deleted successfully.";
        public const string CantFind = "There is no tour.";
        public const string PassivVoice = "It's past time";
        public const string EnterSeatCount = "Enter seat count: ";

        public const string EnterMail = "Enter your mail: ";
        public const string EnterPassword = "Enter your password: ";
        public const string NotEnoughSeats = "Not enough seats in tour";
        public const string EnterIdToCancel = "Enter booking ID to cancel: ";
        public const string BookingCancelled = "Booking cancelled successfully.";
        public const string EnterIdToUpdate = "Enter booking ID to update: ";
        public const string Unauthorized = "You are not authorized to cancel this booking.";
        public const string PriceExc = "Minimum price cannot exceed maximum price";
        public const string dateExc = "Start Date cannot exceed end date";

        public const string ascAndDesc = "1. ASC | 2. DESC";
        public const string EnterOptionalDestination = "Enter destination (optional):";
        public const string EnterMinPrice = "Enter minimum price (optional):";
        public const string EnterMaxPrice = "Enter maximum price (optional):";
        public const string EnterStartDate = "Enter start date (optional):";
        public const string EnterEndDate = "Enter end date (optional):";
        public const string InvalidPriceRange = "Minimum price cannot exceed maximum price.";
        public const string InvalidDateRange = "Start date cannot exceed end date.";

        public const string bigThanZero = "The number must be bigger than zero";
        public const string EnterTopCount = "Enter top count: ";
        public const string EnterTourId = "Enter tour ID: ";
        public const string EnterCustomerName = "Enter customer name:";
        public const string EnterBookingStatus = "Enter booking status (1 for Activate, 2 for Cancelled, leave empty for all):";
        public const string EnterFullName = "Enter your full name: ";
        public const string EnterConfirmPassword = "Enter confirm password: ";
        public const string InvalidDateFormat = "Invalid date format. Use dd.MM.yyyy";

    }
}
