using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    /// <summary>
    /// Egy rendelés feldolgozási állapotát jelölő felsorolási típus.
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// A vendég leadta a rendelést, amely a személyzet elfogadására vagy elutasítására vár.
        /// </summary>
        Submitted,

        /// <summary>
        /// A személyzet elfogadta a rendelést, és megkezdődött az elkészítése.
        /// </summary>
        Accepted,

        /// <summary>
        /// A rendelés elkészült a konyhán, felszolgálásra vár.
        /// </summary>
        Ready,

        /// <summary>
        /// A rendelést a felszolgáló kivitte az asztalhoz.
        /// </summary>
        Served,

        /// <summary>
        /// A személyzet indoklással elutasította a rendelést.
        /// </summary>
        Rejected
    }
}
