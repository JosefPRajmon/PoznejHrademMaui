using Camera.MAUI;
using Camera.MAUI.ZXing;
using PoznejHrademMaui.Components;
using PoznejHrademMaui.DataManager;
using SkiaSharp;

namespace PoznejHrademMaui.Pages;

[QueryProperty(nameof(Camera), "camera")]
public partial class EnigmaPage : ContentPage
{
    DatabaseService _databaseService { get; set; }
    private bool _isProcessingBarcode = false;

    private bool _camera;

    HttpClient Client { get;  } = new HttpClient();
    public bool Camera
    {
        get => _camera;
        set
        {
            _camera = value;
        }
    }
    public EnigmaPage(/*DatabaseService databaseService*/)
    {

        InitializeComponent();
        ConstructorIdenticfunction();

        formColection.ItemsSource = formList;
                    var url = "https://infocentrum.jh.cz/redakce/json.php?akce=data_to_form";

            Client.BaseAddress = new Uri(url);
    }

    private void ConstructorIdenticfunction()
    {
        _databaseService = new DatabaseService();
        cameraView.BarCodeDecoder = new ZXingBarcodeDecoder();
        cameraView.BarCodeOptions = new BarcodeDecodeOptions
        {
            AutoRotate = true,
            PossibleFormats = { BarcodeFormat.QR_CODE },
            ReadMultipleCodes = false,
            TryHarder = true,
            TryInverted = true
        };
    }


    public async Task<PermissionStatus> CheckAndRequestLocationPermission()
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (status == PermissionStatus.Granted)
            return status;

        if (status == PermissionStatus.Denied && DeviceInfo.Platform == DevicePlatform.iOS)
        {
            // Prompt the user to turn on in settings
            // On iOS once a permission has been denied it may not be requested again from the application
            return status;
        }

        if (Permissions.ShouldShowRationale<Permissions.Camera>())
        {
            // Prompt the user with additional information as to why the permission is needed
        }

        status = await Permissions.RequestAsync<Permissions.Camera>();

        return status;
    }

    private void CameraView_Loaded(object sender, EventArgs e)
    {
        try
        {
            cameraView.Camera = cameraView.Cameras[0];
            MainThread.BeginInvokeOnMainThread(async () =>
            {

                if (_camera)
                {
                    SetCameraToQRCode();
                }
                else
                {
                    cameraView.IsVisible = false;
                }

            });

        }
        catch (Exception)
        {

        }
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        await SetCameraToQRCode();
    }

    private async Task SetCameraToQRCode()
    {
        await CheckAndRequestLocationPermission();
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            cameraView.IsVisible = true;
            Enigma.IsVisible=false;
            await cameraView.StartCameraAsync();
        });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateEnigma();
    }

    private void UpdateEnigma()
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            List< ScannedCode > enigma = await _databaseService.GetScannedCodesAsync();
            enigmaProgres.ItemsSource = enigma;
            int isScaned = 0;
            foreach (ScannedCode word in enigmaProgres.ItemsSource)
            {
                if (word.IsScanned)
                    isScaned++;
            }
            if (isScaned == 8)
                FormSL.IsVisible = true;
        });
    }

    private void ScrollView_SizeChanged(object sender, EventArgs e)
    {
        cameraView.HeightRequest = (double)((ScrollView)sender).Height;
        cameraView.WidthRequest = (double)((ScrollView)sender).Width;
    }

    private async void cameraView_BarcodeDetected(object sender, Camera.MAUI.ZXingHelper.BarcodeEventArgs args)
    {
        if (_isProcessingBarcode)
            return;

        _isProcessingBarcode = true;

        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            cameraView.IsVisible = false;
            Enigma.IsVisible = true;
            await cameraView.StopCameraAsync();
        });

        await Task.Run(async () =>
        {
            ScannedCode scannedCode = await _databaseService.GetScannedCodesAsync(args.Result[0].Text);
            if (scannedCode is null)
            {
                MainThread.BeginInvokeOnMainThread(async () => await DisplayAlertAsync((string)Application.Current.Resources["errorTitle"], (string)Application.Current.Resources["errorMessage"], "OK"));
            }
            else
            {
                scannedCode.Enigma = scannedCode.QRCodeText;
                int i = await _databaseService.UpdateScannedCodeAsync(scannedCode);
                if (i == 1)
                {
                    MainThread.BeginInvokeOnMainThread(() => OnAppearing());
                }
            }

            _isProcessingBarcode = false; // Reset flag after processing
        });
    }


    //Formuláø
    List<string> formList = new List<string>() {
    "Úspìšnì jsi vyluštil/a tajenku! Vyplnìním a odeslánín formuláøe se mùžeš pøihlásit do slosování o ceny.",
    "Nezapomeò ještì poslat foto vstupenky èi razítka z navštíveného objektu na e-mail info@jh.cz",
    "Vyplnìním a odesláním formuláøe pro slosování v rámci interaktivního prùvodce Poznej Hradec dávám souhlas se zpracováním svých osobních údajù ve smyslu naøízení Evropského parlamentu a Rady (EU) 2016/679 (GDPR\"). Správce údajù mìsto Jindøichùv Hradec tyto údaje zpracuje pouze k úèelu vyhodnocení soutìže a bude je uchovávat pouze po nezbytnì nutnou dobu. Svùj souhlas mùžete kdykoliv odvolat bez jakýchkoliv sankcí, rovnìž tak požíváte práv ve smyslu èl. 15 až 22 GDPR."
    };
    private async void SendForm(object sender, EventArgs e)
    {
        if (IsFormValid())
        {
            if (!EmailInput.Text.Contains("@"))
            {
                Backdata.Text = "Zadejte platný email";
                Backdata.TextColor = Colors.Red;

            }
            else
            {
                try
                {

                    Backdata.Text = ""; //await response.Content.ReadAsStringAsync();
                    Backdata.TextColor = Colors.Black;
                    var files = await MediaPicker.Default.PickPhotosAsync(new MediaPickerOptions
                    {
                        SelectionLimit = 1
                    });
                    sendNV.IsEnabled = false;
                    sendVV.IsEnabled = false;
                    using (var fileStream = await files[0].OpenReadAsync())
                    {
                        var originalBitmap = SKBitmap.Decode(fileStream);

                        int originalWidth = originalBitmap.Width;
                        int originalHeight = originalBitmap.Height;

                        int maxWidth = 900;
                        int newWidth, newHeight;

                        if (originalWidth > maxWidth)
                        {
                            newWidth = maxWidth;
                            newHeight = (int)((float)originalHeight * maxWidth / originalWidth);
                        }
                        else
                        {
                            newWidth = originalWidth;
                            newHeight = originalHeight;
                        }

                        var resizedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

                        using (var resizedStream = new MemoryStream())
                        {
                            resizedBitmap.Encode(resizedStream, SKEncodedImageFormat.Jpeg, 100);
                            var resizedBytes = resizedStream.ToArray();
                            var base64Image = Convert.ToBase64String(resizedBytes);


                            if (await SendData(base64Image))
                            {
                                NameInput.Text = "";
                                LastNameInput.Text = "";
                                Streedinput.Text = "";
                                CityInput.Text = "";
                                PScInput.Text = "";
                                EmailInput.Text = "";
                                PhoneInput.Text = "";

                            }
                            else
                                throw new Exception("Failed to send data");
                        }
                    }
                }
                catch (Exception)
                {

                    Backdata.Text = "Nepovedlo se nahrát Fotografii";
                    Backdata.TextColor = Colors.Red;
                }
            }


        }
        else
        {
            if (NameInput.Text == null) NameInput.PlaceholderColor = Colors.Red;
            if (LastNameInput.Text == null) LastNameInput.PlaceholderColor = Colors.Red;
            if (Streedinput.Text == null) Streedinput.PlaceholderColor = Colors.Red;
            if (CityInput.Text == null) CityInput.PlaceholderColor = Colors.Red;
            if (PScInput.Text == null) PScInput.PlaceholderColor = Colors.Red;
            if (EmailInput.Text == null) EmailInput.PlaceholderColor = Colors.Red;


            if (PhoneInput.Text == null) PhoneInput.PlaceholderColor = Colors.Red;
        }

    }
    private async void TakePhotoSendForm(object sender, EventArgs e)
    {
        if (IsFormValid())
        {
            try
            {

                Backdata.Text = ""; //await response.Content.ReadAsStringAsync();
                Backdata.TextColor = Colors.Black;
                var file = await MediaPicker.CapturePhotoAsync();
                sendNV.IsEnabled = false;
                sendVV.IsEnabled = false;
                using (var fileStream = await file.OpenReadAsync())
                {
                    var originalBitmap = SKBitmap.Decode(fileStream);

                    int originalWidth = originalBitmap.Width;
                    int originalHeight = originalBitmap.Height;

                    int maxWidth = 900;
                    int newWidth, newHeight;

                    if (originalWidth > maxWidth)
                    {
                        newWidth = maxWidth;
                        newHeight = (int)((float)originalHeight * maxWidth / originalWidth);
                    }
                    else
                    {
                        newWidth = originalWidth;
                        newHeight = originalHeight;
                    }

                    var resizedBitmap = originalBitmap.Resize(new SKImageInfo(newWidth, newHeight), new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

                    using (var resizedStream = new MemoryStream())
                    {
                        resizedBitmap.Encode(resizedStream, SKEncodedImageFormat.Jpeg, 100);
                        var resizedBytes = resizedStream.ToArray();
                        var base64Image = Convert.ToBase64String(resizedBytes);

                        if (await SendData(base64Image))
                        {
                            NameInput.Text = "";
                            LastNameInput.Text = "";
                            Streedinput.Text = "";
                            CityInput.Text = "";
                            PScInput.Text = "";
                            EmailInput.Text = "";
                            PhoneInput.Text = "";

                        }
                        else
                            throw new Exception("Failed to send data");
                    }
                }

            }
            catch (Exception)
            {
                sendNV.IsEnabled = true;
                sendVV.IsEnabled = true;
                Backdata.Text = "Nepovedlo se nahrát Fotografii";
                Backdata.TextColor = Colors.Red;
            }

        }
        else
        {
            if (NameInput.Text == null) NameInput.PlaceholderColor = Colors.Red;
            if (LastNameInput.Text == null) LastNameInput.PlaceholderColor = Colors.Red;
            if (Streedinput.Text == null) Streedinput.PlaceholderColor = Colors.Red;
            if (CityInput.Text == null) CityInput.PlaceholderColor = Colors.Red;
            if (PScInput.Text == null) PScInput.PlaceholderColor = Colors.Red;
            if (EmailInput.Text == null) EmailInput.PlaceholderColor = Colors.Red;
            if (PhoneInput.Text == null) PhoneInput.PlaceholderColor = Colors.Red;
        }

    }

    private bool IsFormValid()
    {
        return !string.IsNullOrWhiteSpace(NameInput.Text) && !string.IsNullOrWhiteSpace(LastNameInput.Text) && !string.IsNullOrWhiteSpace(Streedinput.Text) && !string.IsNullOrWhiteSpace(CityInput.Text) && !string.IsNullOrWhiteSpace(PScInput.Text) && !string.IsNullOrWhiteSpace(EmailInput.Text) && EmailInput.Text.Contains("@") && !string.IsNullOrWhiteSpace(PhoneInput.Text);
    }

    public async Task<bool> SendData(string photo)
    {
        try
        {
            MultipartFormDataContent form = new MultipartFormDataContent();

            form.Add(new StringContent(NameInput.Text), "name");
            form.Add(new StringContent(LastNameInput.Text), "surname");
            form.Add(new StringContent(Streedinput.Text), "street");
            form.Add(new StringContent(CityInput.Text), "town");
            form.Add(new StringContent(PScInput.Text), "psc");
            form.Add(new StringContent(EmailInput.Text), "email");
            form.Add(new StringContent(PhoneInput.Text), "phone");
            form.Add(new StringContent(photo), "vstupenka");
            var content = form;
            HttpResponseMessage response = await Client.PostAsync( Client.BaseAddress, content);
            var result = await response.Content.ReadAsStringAsync();
            Backdata.TextColor = Colors.Red;
            if (result.Contains("{\"response\":\"1\"}"))
            {
                Backdata.BackgroundColor = Colors.Green;
                Backdata.Text = "Vše úspìsnì odeslalo.";
            }
            else Backdata.Text = "Omlouváme se. vyskytla se chyba. zkuste to prosím pozdìko.";

            Backdata.TextColor = Colors.Black;


            Backdata.TextColor = Colors.Black;
            return true;
        }
        catch (Exception ex)
        {
           await DisplayAlertAsync("chyba", ex.Message, "OK");
            return false;
        }
    }


}
