using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DistanceConverter.Views;

public partial class WeightPage : ContentPage
{
    private double KeyValue = 0;
    
    private double dbl_p2p = 1;
    private double dbl_p2o = 16;
    private double dbl_p2g = 453.592;
    private double dbl_p2k = 0.453592;
    private double dbl_p2u = 0.0005;
    private double dbl_p2mi = 453592;
    private double dbl_p2mt = 0.000453592;
    public WeightPage()
    
    {
        InitializeComponent();
        Title = "Distance  Converter";

        ToolbarItem tbi = new ToolbarItem();
        tbi.Text = "About";
        this.ToolbarItems.Add(tbi);

        tbi.Clicked += delegate
        {
            Navigation.PushAsync(new AboutPage());
        };
    }
    private void Clear_OnClicked(object sender, EventArgs e)
    {
        txtPounds.Text = "";
        txtOunces.Text = "";
        txtGrams.Text = "";
        txtKilograms.Text = "";
        txtUSTons.Text = "";
        txtMilligrams.Text = "";
        txtMetricTons.Text = "";
    }

    private void Convert_OnClicked(object sender, EventArgs e)
    {
        txtPounds.Text = (KeyValue * dbl_p2p).ToString("g9");
        txtOunces.Text = (KeyValue * dbl_p2o).ToString("g9");
        txtGrams.Text = (KeyValue * dbl_p2g).ToString("g9");
        txtKilograms.Text = (KeyValue * dbl_p2k).ToString("g9");
        txtUSTons.Text = (KeyValue * dbl_p2u).ToString("g9");
        txtMilligrams.Text = (KeyValue * dbl_p2mi).ToString("g9");
        txtMetricTons.Text = (KeyValue * dbl_p2mt).ToString("g9");
    }

    private void TxtPounds_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //p2p
        double dblNumber;
        var isvalid = Double.TryParse(txtPounds.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2p;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtOunces_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //p2o
        double dblNumber;
        var isvalid = Double.TryParse(txtOunces.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2o;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtGrams_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //p2g
        double dblNumber;
        var isvalid = Double.TryParse(txtGrams.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2g;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtKilograms_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2mi
        double dblNumber;
        var isvalid = Double.TryParse(txtKilograms.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2k;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtUSTons_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2nm
        double dblNumber;
        var isvalid = Double.TryParse(txtUSTons.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2u;
        }
        else
        {
            KeyValue = 0;
        }
    }

    private void TxtMilligrams_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2k
        double dblNumber;
        var isvalid = Double.TryParse(txtMilligrams.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2mi;
        }
        else
        {
            KeyValue = 0;
        }
    }
    
    private void TxtMetricTons_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        //m2m
        double dblNumber;
        var isvalid = Double.TryParse(txtMetricTons.Text, out dblNumber);

        if (isvalid && dblNumber != 0)
        {
            KeyValue = dblNumber / dbl_p2mt;
        }
        else
        {
            KeyValue = 0;
        }
    }
}