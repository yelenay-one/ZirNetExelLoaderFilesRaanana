using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ZirNetExelLoader
{
    public class InvoiceDetailsDataForDorAlon
    {
        #region Prop

        string carNum;
        public string CarNum
        {
            get { return carNum; }
            //set { productName = value; }
        }


       string new_sugdelek;
        public string New_SugDelek
        {
            get { return new_sugdelek; }
        }

        DateTime taarihHishbonitDate;
        public DateTime TaarihHishbonitDate
        {
            get { return taarihHishbonitDate; }
        }

        DateTime buyDate;
        public DateTime BuyDate
        {
            get { return buyDate; }
        }


        string stationNum;
        public string StationNum
        {
            get { return stationNum; }
        }

        string stationName;
        public string StationName
        {
            get { return stationName; }
        }


         int actionType;
        public int ActionType
        {
            get { return actionType; }
        }

        decimal pricePerUnit;
        public decimal PricePerUnit
        {
            get { return pricePerUnit; }
        }

        decimal fuelAmount;
        public decimal FuelAmount
        {
            get { return fuelAmount; }
        }


        decimal oilAmount;
        public decimal OilAmount
        {
            get { return oilAmount; }
        }


        decimal fuelPrice;
        public decimal FuelPrice
        {
            get { return fuelPrice; }
        }

        decimal kilometrag;
        public decimal Kilometrag
        {
            get { return kilometrag; }
        }


        decimal fuelQuantity;
        public decimal FuelQuantity
        {
            get { return fuelQuantity; }
        }


        decimal extendedamount;
        public decimal Extendedamount
        {
            get { return extendedamount; }
        }


        decimal totalamountlessfreight;
        public decimal Totalamountlessfreight
        {
            get { return totalamountlessfreight; }
        }



        decimal tax;
        public decimal Tax
        {
            get { return tax; }
        }


        string productName;
        public string ProductName
        {
            get { return productName; }
            //set { productName = value; }
        }



        decimal kamutSaahakol;
        public decimal KamutSaahakol
        {
            get { return kamutSaahakol; }
        }

       



        public InvoiceDetailsDataForDorAlon(string _carNum, string _new_sugdelek, DateTime _taarihHishbonitDate, DateTime _buyDate,
            string _stationNum, string _stationName, int _actionType, decimal _pricePerUnit, decimal _fuelAmount, decimal _oilAmount,
            decimal _fuelPrice, decimal _kilometrag,decimal _fuelQuantity, decimal _extendedamount,decimal _totalamountlessfreight,
            decimal _tax)
        {
            carNum = _carNum;
            new_sugdelek = _new_sugdelek;
            taarihHishbonitDate = _taarihHishbonitDate;
            buyDate = _buyDate;
            stationNum = _stationNum;
            stationName = _stationName;
            actionType = _actionType;
            pricePerUnit = _pricePerUnit;
            fuelAmount = _fuelAmount;
            oilAmount = _oilAmount;
            fuelPrice = _fuelPrice;
            kilometrag = _kilometrag;
            fuelQuantity = _fuelQuantity;
            extendedamount= _extendedamount;
            totalamountlessfreight = _totalamountlessfreight;
            tax = _tax;
        }


























        #endregion Prop

    }
}