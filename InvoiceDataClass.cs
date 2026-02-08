using System.Collections.Generic;

//keep unificated(undepend from provider type) selected data for helpers


internal class InvoiceData
{

    #region Prop

    string invoiceName;
    public string InvoiceName
    {
        get { return invoiceName; }
        // set { invoiceName = value; }
    }

    string taarihHisbonit;
    public string TaarihHisbonit
    {
        get { return taarihHisbonit; }
        //set { taarihHisbonit = value; }
    }
    /*
    string taarihTipul;
    public string TaarihTipul
    {
        get { return taarihTipul; }
        //set { taarihHisbonit = value; }
    }*/


    string freihtammount;
    public string Freihtammount
    {
        get { return freihtammount; }
        //set { freihtammount = value; }
    }

    private SortedDictionary<string, InvoiceDetailsData> invoiceDetails;

    public SortedDictionary<string, InvoiceDetailsData> Details
    {
        get { return invoiceDetails; }
        //set { invoiceDetails = value; }
    }


    #endregion Prop


    #region Constructors

    internal InvoiceData() { }

   
    internal InvoiceData(string _invoiceName, string _taarihHisbonit, string _freihtammount, SortedDictionary<string, InvoiceDetailsData> _details)
    {
      
        invoiceName = _invoiceName;
        taarihHisbonit = _taarihHisbonit;
        freihtammount = _freihtammount;
        invoiceDetails = _details;
    }

    #endregion Constructors

}

internal class InvoiceDetailsData
{

    #region Prop

    string timeTipul;
    public string TimeTipul
    {
        get { return timeTipul; }
    }

    string productName;
    public string ProductName
    {
        get { return productName; }
        //set { productName = value; }
    }


    decimal pricePerUnit;
    public decimal PricePerUnit
    {
        get { return pricePerUnit; }       
    }

    decimal kamutSaahakol;
    public decimal KamutSaahakol
    {
        get { return kamutSaahakol; }        
    }

    decimal kilometrag;
    public decimal Kilometrag
    {
        get { return kilometrag; }        
    }


    decimal tax;
    public decimal Tax
    {
        get { return tax; }       
    }


    string descriptionInvDetails;
    public string DescriptionInvDetails
    {
        get { return descriptionInvDetails; }        
    }

    string carN;
    public string CarN
    {
        get { return carN; }       
    }

    int sugPaula;
    public int SugPaula
    {
        get { return sugPaula; }        
    }

    int sugDelekPKvalue;
    public int SugDelekPKvalue
    {
        get { return sugDelekPKvalue; }        
    }

    string sugDelek;
    public string SugDelek
    {
        get { return sugDelek; }        
    }

    string shemTahana;
    public string ShemTahana
    {
        get { return shemTahana; }        
    }

    string electricStation;
    public string ElectricStation
    {
        get { return electricStation; }
    }

    string mesparTahana;
    public string MesparTahana
    {
        get { return mesparTahana; }       
    }

    string taarihTipul;
    public string TaarihTipul
    {
        get { return taarihTipul; }       
    }

    decimal agratrishui;
    public decimal AgratRishui
    {
        get { return agratrishui; }
    }

    decimal insurence;
    public decimal Insurence
    {
        get { return insurence; }
    }

    bool isAvis;
    public bool IsAvis
    {
        get { return isAvis; }        
    }

    bool isPaz;
    public bool IsPaz
    {
        get { return isPaz; }
    }
    bool isShtifomat = false;
    public bool IsShtifomat
    {
        get { return isShtifomat; }
    }

    /*bool klitatdelek;
    public bool Klitatdelek
    {
        get { return klitatdelek; }
    }*/

  /*  bool zikuy;
    public bool Zikuy
    {
        get { return zikuy; }
    }*/

   /* decimal kilometraj;
    public decimal Kilometraj
    {
        get { return kilometrag; }
    }*/

    decimal camutdelek;
    public decimal Camutdelek
    {
        get { return camutdelek; }
    }

    decimal shumdelek;
    public decimal Shumdelek
    {
        get { return shumdelek; }
    }

    decimal schumshemen;
    public decimal Schumshemen
    {
        get { return schumshemen; }
    }

    decimal shumsherutim;
    public decimal Shumsherutim
    {
        get { return shumsherutim; }
    }
    decimal shumshonot;
    public decimal Shumshonot
    {
        get { return shumshonot; }
    }
    decimal shumnosaf;
    public decimal Shumnosaf
    {
        get { return shumnosaf; }
    }
    /*string mispartahanaa;
    public string Mispartahanaa
    {
        get { return mispartahanaa; }
    }*/

    decimal camutshemen;
    public decimal Camutshemen
    {
        get { return camutshemen; }
    }

    decimal maamdelek;
    public decimal Maamdelek
    {
        get { return maamdelek; }
    }

    decimal maamshemen;
    public decimal Maamshemen
    {
        get { return maamshemen; }
    }

    decimal maamsherutim;
    public decimal Maamsherutim
    {
        get { return maamsherutim; }
    }

    decimal maamshonot;
    public decimal Maamshonot
    {
        get { return maamshonot; }
    }

    decimal maamnosaf;
    public decimal Maamnosaf
    {
        get { return maamnosaf; }
    }

   /* decimal kamutsahhakol;
    public decimal Kamutsahhakol
    {
        get { return kamutsahhakol; }
    }*/

    decimal masheva;
    public decimal Masheva
    {
        get { return masheva; }
    }

    decimal mehirmumlatz;
    public decimal Mehirmumlatz
    {
        get { return mehirmumlatz; }
    }

   /* decimal zikuy_mehir_leehida;
    public decimal Zikuy_mehir_leehida
    {
        get { return zikuy_mehir_leehida; }
    }*/

  /*  decimal zikuy_maam;
    public decimal Zikuy_maam
    {
        get { return zikuy_maam; }
    }*/

    SortedDictionary<string, decimal> specialProducts;
    public SortedDictionary<string, decimal> SpecialProducts
    {
        get { return specialProducts; }
    }


    #endregion Prop


    #region Constructors

    internal InvoiceDetailsData()
    { }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, decimal _camutdelek, string _stationName, string _taarihTipul, string _description, string _sugDelek, int _sugDelekPKvalue)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        sugDelek = _sugDelek;
        sugDelekPKvalue = _sugDelekPKvalue;
        camutdelek = _camutdelek;
        shemTahana = _stationName;
        taarihTipul = _taarihTipul;
    }
    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description, string _taarihTipul, decimal _agratrishui, decimal _insurence, SortedDictionary<string, decimal> _specialProducts)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        taarihTipul = _taarihTipul;
        specialProducts = _specialProducts;
        agratrishui = _agratrishui;
        insurence = _insurence;
    }
    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;       
        tax = _tax;       
        descriptionInvDetails = _description;
    }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description, string _taarihTipul, SortedDictionary<string, decimal> _specialProducts)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        taarihTipul = _taarihTipul;
        specialProducts = _specialProducts;
    }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description, string _taarihTipul, bool _isAvis, SortedDictionary<string, decimal> _specialProducts)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        taarihTipul = _taarihTipul;
        isAvis = _isAvis;
        specialProducts = _specialProducts;
    }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description, string _taarihTipul)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        taarihTipul = _taarihTipul;
    }
    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit, decimal _kamutSaahakol, decimal _tax, string _description, string _taarihTipul, bool _isShtifomat)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol;
        productName = _productName;
        pricePerUnit = _pricePerUnit;
        tax = _tax;
        descriptionInvDetails = _description;
        taarihTipul = _taarihTipul;
        isShtifomat = _isShtifomat;
    }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit_shumHiuv, decimal _kamutSaahakol_kamutDelek, decimal _tax, string _description, int _sugPaula, int _sugDelekPKvalue, string _sugDelek, decimal _kilometrag, string _shemTahana)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol_kamutDelek;
        productName = _productName;
        pricePerUnit = _pricePerUnit_shumHiuv;
        tax = _tax;
        descriptionInvDetails = _description;
        sugPaula = _sugPaula;
        sugDelek = _sugDelek;
        sugDelekPKvalue = _sugDelekPKvalue;
        kilometrag = _kilometrag;
        shemTahana = _shemTahana;
    }

    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit_shumHiuv, decimal _kamutSaahakol_kamutDelek, decimal _tax, string _description, int _sugPaula, int _sugDelekPKvalue, string _sugDelek, decimal _kilometrag, string _shemTahana, string _mesparTahana, string _taarihTipul)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol_kamutDelek;
        productName = _productName;
        pricePerUnit = _pricePerUnit_shumHiuv;
        tax = _tax;
        descriptionInvDetails = _description;
        sugPaula = _sugPaula;
        sugDelek = _sugDelek;
        sugDelekPKvalue = _sugDelekPKvalue;
        kilometrag = _kilometrag;
        shemTahana = _shemTahana;
        mesparTahana = _mesparTahana;
        taarihTipul = _taarihTipul;
    }
    /// <summary>
    /// Delek CSV
    /// </summary>
    /// <param name="_carN"></param>
    /// <param name="_productName"></param>
    /// <param name="_pricePerUnit_shumHiuv"></param>
    /// <param name="_kamutSaahakol_kamutDelek"></param>
    /// <param name="_tax"></param>
    /// <param name="_description"></param>
    /// <param name="_sugPaula"></param>
    /// <param name="_sugDelekPKvalue"></param>
    /// <param name="_sugDelek"></param>
    /// <param name="_kilometrag"></param>
    /// <param name="_shemTahana"></param>
    /// <param name="_mesparTahana"></param>
    /// <param name="_taarihTipul"></param>
    internal InvoiceDetailsData(string _carN, string _productName, decimal _pricePerUnit_shumHiuv, decimal _kamutSaahakol_kamutDelek, decimal _tax, string _description, int _sugDelekPKvalue, string _sugDelek, decimal _kilometrag, string _shemTahana, string _mesparTahana, string _taarihTipul, string _timeTipul)
    {
        carN = _carN;
        kamutSaahakol = _kamutSaahakol_kamutDelek;
        productName = _productName;
        pricePerUnit = _pricePerUnit_shumHiuv;
        tax = _tax;
        descriptionInvDetails = _description;
        sugDelek = _sugDelek;
        sugDelekPKvalue = _sugDelekPKvalue;
        kilometrag = _kilometrag;
        shemTahana = _shemTahana;
        mesparTahana = _mesparTahana;
        taarihTipul = _taarihTipul;
        timeTipul = _timeTipul;
    }

    /// <summary>
    /// Paz Arguments
    /// </summary>
    internal InvoiceDetailsData(string _carN, string _productName, decimal _kilometraj, int _sugPaula, decimal _camutdelek, decimal _shumdelek, decimal _schumshemen, decimal _shumsherutim, decimal _shumshonot,
        decimal _shumnosaf, string _mispartahanaa, decimal _camutshemen, decimal _maamdelek, decimal _maamshemen, decimal _maamsherutim, decimal _maamshonot, decimal _maamnosaf, decimal _priceperunit, decimal _tax, decimal _kamutsahhakol, decimal _masheva, decimal _mehirmumlatz, bool _isPaz, string _TaarihTipul, string _description, string _sugdelek)
    {
        carN = _carN;
        productName = _productName;
        //kilometraj = _kilometraj;
        kilometrag = _kilometraj;
        sugPaula = _sugPaula;
        camutdelek = _camutdelek;
        shumdelek = _shumdelek;
        schumshemen = _schumshemen;
        shumsherutim = _shumsherutim;
        shumshonot = _shumshonot;
        shumnosaf = _shumnosaf;
        mesparTahana = _mispartahanaa;
        shemTahana = MesparTahana;
        camutshemen = _camutshemen;
        maamdelek = _maamdelek;
        maamshemen = _maamshemen;
        maamsherutim = _maamsherutim;
        maamshonot = _maamshonot;
        maamnosaf = _maamnosaf;
        pricePerUnit = _priceperunit;
        tax = _tax;
        //kamutsahhakol = _kamutsahhakol;
        kamutSaahakol = _kamutsahhakol;
        masheva = _masheva;
        mehirmumlatz = _mehirmumlatz;
        isPaz = _isPaz;
        taarihTipul = _TaarihTipul;
        sugDelek = _sugdelek;
        sugDelekPKvalue = Factory.GetFuelTypePKIndex(sugDelek);
        //sugDelekPKvalue = 
        descriptionInvDetails = _description;

    }

    #endregion Constructors
}