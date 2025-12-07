using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace RentACarApp.Models
{
    // Ye class Asli Bank/Stripe ki acting karegi
    public static class PaymentGateway
    {
        public static bool ProcessRefund(string bookingId, decimal amount)
        {
            // ASAL LOGIC: Yahan Stripe API call hoti hai.
            // e.g. Stripe.Refund.Create(bookingId);

            // SIMULATION: Hum assume karte hain ke bank ne OK kar diya.
            return true;
        }
    }
}