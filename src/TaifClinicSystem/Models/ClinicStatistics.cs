using System;
using System.Collections.Generic;

namespace TaifClinicSystem.Models
{
    // Calculates clinic appointment counts and revenue statistics
    public class ClinicStatistics
    {
        public int TotalAppointments { get; private set; }
        public int ConfirmedCount { get; private set; }
        public int CompletedCount { get; private set; }
        public int CancelledCount { get; private set; }
        public decimal TotalRevenue { get; private set; }
        public decimal AverageFee { get; private set; }

        public ClinicStatistics(
            int totalAppointments,
            int confirmedCount,
            int completedCount,
            int cancelledCount,
            decimal totalRevenue,
            decimal averageFee)
        {
            TotalAppointments = totalAppointments;
            ConfirmedCount = confirmedCount;
            CompletedCount = completedCount;
            CancelledCount = cancelledCount;
            TotalRevenue = totalRevenue;
            AverageFee = averageFee;
        }

        // Compute financial and operational metrics from appointments list
        public static ClinicStatistics Calculate(List<Appointment> appointments)
        {
            if (appointments == null || appointments.Count == 0)
                return new ClinicStatistics(0, 0, 0, 0, 0m, 0m);

            int total = appointments.Count;
            int confirmed = 0;
            int completed = 0;
            int cancelled = 0;
            decimal revenue = 0m;
            int activeCount = 0;

            foreach (var appt in appointments)
            {
                if (appt.Status == "مكتمل")
                    completed++;
                else if (appt.Status == "ملغي")
                    cancelled++;
                else
                    confirmed++;

                if (appt.IsRevenueCounted())
                {
                    revenue += appt.Fee;
                    activeCount++;
                }
            }

            decimal average = activeCount > 0 ? Math.Round(revenue / activeCount, 2) : 0m;
            return new ClinicStatistics(total, confirmed, completed, cancelled, revenue, average);
        }
    }
}
