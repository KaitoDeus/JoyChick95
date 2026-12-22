using System;
using System.Collections.Generic;

namespace JoyChick95
{
    [Serializable]
    public class OrderTicket
    {
        public int ticketId;
        public CustomerAgent customer;
        public MenuItemType dishType;
        public bool isTakeHome;
        public bool isDelivery3PL;
        public FloorZoneId targetFloor = FloorZoneId.Floor1;
        public int priceVnd = 45000;
        public float createdTime;

        public bool dishPrepped;
        public bool drinkPrepped;
        public bool gsVerified;
        public bool cpChecked;
        public bool transferredUpstairs;
        public bool isCompleted;
        public bool isExpiredOrFailed;

        public bool IsReadyForHandoff => dishPrepped && drinkPrepped && gsVerified && cpChecked && !isCompleted;
    }

    /// <summary>Kitchen Display System (KDS) & Counter active ticket tracker.</summary>
    public class OrderKDS
    {
        private int _nextId = 1;
        public readonly List<OrderTicket> ActiveTickets = new();

        public OrderTicket CreateTicket(CustomerAgent customer, MenuItemType dish, bool takeHome, FloorZoneId floor, int price, bool delivery3PL = false)
        {
            var t = new OrderTicket
            {
                ticketId = _nextId++,
                customer = customer,
                dishType = dish,
                isTakeHome = takeHome,
                isDelivery3PL = delivery3PL,
                targetFloor = floor,
                priceVnd = price,
                createdTime = UnityEngine.Time.time
            };
            ActiveTickets.Add(t);
            return t;
        }

        public OrderTicket FindFirstNeedingKitchenPrep()
        {
            foreach (var t in ActiveTickets)
                if (!t.isCompleted && !t.dishPrepped) return t;
            return null;
        }

        public OrderTicket FindFirstNeedingDrink()
        {
            foreach (var t in ActiveTickets)
                if (!t.isCompleted && !t.drinkPrepped) return t;
            return null;
        }

        public OrderTicket FindFirstNeedingGSCheck()
        {
            foreach (var t in ActiveTickets)
                if (!t.isCompleted && t.dishPrepped && !t.gsVerified) return t;
            return null;
        }

        public OrderTicket FindFirstNeedingCPOrHandoff()
        {
            foreach (var t in ActiveTickets)
                if (!t.isCompleted && t.gsVerified) return t;
            return null;
        }

        public void CompleteTicket(OrderTicket ticket)
        {
            if (ticket == null) return;
            ticket.isCompleted = true;
            ActiveTickets.Remove(ticket);
        }

        public void CancelTicket(OrderTicket ticket)
        {
            if (ticket == null) return;
            ticket.isExpiredOrFailed = true;
            ActiveTickets.Remove(ticket);
        }
    }
}
