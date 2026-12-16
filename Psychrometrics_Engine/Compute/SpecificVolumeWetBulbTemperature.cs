/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *                                           
 *                                                                              
 * The BHoM is free software: you can redistribute it and/or modify         
 * it under the terms of the GNU Lesser General Public License as published by  
 * the Free Software Foundation, either version 3.0 of the License, or          
 * (at your option) any later version.                                          
 *                                                                              
 * The BHoM is distributed in the hope that it will be useful,              
 * but WITHOUT ANY WARRANTY; without even the implied warranty of               
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the                 
 * GNU Lesser General Public License for more details.                          
 *                                                                            
 * You should have received a copy of the GNU Lesser General Public License     
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.      
 */

using System.ComponentModel;
using BH.oM.Base.Attributes;
using BH.oM.Quantities.Attributes;
using BH.Engine.Units;

namespace BH.Engine.Psychrometrics
{
    public static partial class Compute
    {
        [Description("Calculates specific volume from dry-bulb temperature and wet-bulb temperature.")]
        [Input("dryBulbTemperature", "Dry-bulb temperature.", typeof(Temperature))]
        [Input("wetBulbTemperature", "Wet-bulb temperature.", typeof(Temperature))]
        [Input("pressure", "Pressure.", typeof(Pressure))]
        [Output("specificVolume", "Specific volume.", typeof(VolumePerQuantity))]
        public static double SpecificVolumeWetBulbTemperature(double dryBulbTemperature, double wetBulbTemperature, double pressure)
        {
            if (dryBulbTemperature < 100 || wetBulbTemperature < 100)
            {
                // This warning is added because this method used to take temperatures in C.
                Base.Compute.RecordWarning("It looks like you have entered a temperature in Celsius/Fahrenheit instead of Kelvin. Check your inputs.");
            }
            PsychroLib.Psychrometrics psy = new PsychroLib.Psychrometrics(PsychroLib.UnitSystem.SI);
            double humidityRatio = psy.GetHumRatioFromTWetBulb(dryBulbTemperature.ToDegreeCelsius(), wetBulbTemperature.ToDegreeCelsius(), pressure);
            return psy.GetMoistAirVolume(dryBulbTemperature.ToDegreeCelsius(), humidityRatio, pressure);
        }
    }
}






