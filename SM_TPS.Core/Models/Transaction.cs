using System;
using System.Collections.Generic;
using System.Linq;

namespace SM_TPS.Core.Models
{
    /// <summary>
    /// Represents a completed, immutable sales transaction.
    /// Subtotal, VAT, and TotalAmount are computed from the Items collection.
    /// </summary>
    public class Transaction
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        /// <summary>Date and time when the transaction was finalized.</summary>
        public DateTime Timestamp { get; init; } = DateTime.Now;

        public IReadOnlyList<CartItem> Items { get; init; } = new List<CartItem>();

        /// <summary>Sum of all line totals before tax.</summary>
        public decimal Subtotal => Items.Sum(i => i.LineTotal);

        /// <summary>VAT at 15%.</summary>
        public decimal VAT => Subtotal * 0.15m;

        /// <summary>Final amount including VAT.</summary>
        public decimal TotalAmount => Subtotal + VAT;

        /// <summary>Total number of individual items purchased.</summary>
        public int TotalItemCount => Items.Sum(i => i.Quantity);
    }
}
