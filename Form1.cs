using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Converter;
using YoutubeExplode.Playlists;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.Streams;

namespace YoutubeDownloader
{
    public partial class Form1 : Form
    {
        private readonly YoutubeClient _youtube;
        // FFmpeg'in exe olarak proje dizininde olması gerekir.
        private readonly string _ffmpegPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ffmpeg.exe");
        private CancellationTokenSource? _cts;

        public Form1()
        {
            InitializeComponent();
            _youtube = new YoutubeClient();
            // Varsayılan olarak masaüstünü ayarla
            txtPath.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            CheckFFmpeg();
        }

        private void btnSelectPath_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "İndirilecek Konumu Seç (Saçma sapan yerler seçme)";
                fbd.UseDescriptionForTitle = true;
                // Eğer mevcut bir yol varsa oradan başla
                if (Directory.Exists(txtPath.Text))
                {
                    fbd.InitialDirectory = txtPath.Text;
                }

                if (fbd.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(fbd.SelectedPath))
                {
                    txtPath.Text = fbd.SelectedPath;
                    Log($"Konum değiştirildi: {fbd.SelectedPath}");
                }
            }
        }

        private void CheckFFmpeg()
        {
            // 1. Kısayol (.lnk) kontrolü (Kullanıcı hatası)
            if (File.Exists(_ffmpegPath + ".lnk"))
            {
                MessageBox.Show("Sen ciddi misin?\n\n" +
                    "Klasöre ffmpeg.exe'nin kendisini değil, KISAYOLUNU atmışsın!\n" +
                    "Bilgisayar kullanmayı yeni mi öğreniyorsun?\n\n" +
                    "O kısayolu sil ve .exe dosyasının ASLINI kopyala.", "Büyük Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log("HATA: Kullanıcı exe yerine kısayol atmış...");
                return;
            }

            if (!File.Exists(_ffmpegPath))
            {
                MessageBox.Show("ffmpeg.exe BULUNAMADI!\n\n" +
                    $"Aranan Yol: {_ffmpegPath}\n\n" +
                    "Lütfen indirdiğin zip'in içindeki 'bin' klasöründen ffmpeg.exe dosyasını alıp buraya koy.\n" +
                    "Kısayol değil, dosyanın kendisi!", "Eksik Dosya", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Log("UYARI: ffmpeg.exe eksik. Dönüştürme işlemi başarısız olacak.");
            }
            else
            {
                Log("FFmpeg bulundu. Dönüşüme hazır.");
            }
        }

        private void Log(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Log(message)));
                return;
            }
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void UpdateStatus(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateStatus(message)));
                return;
            }
            lblStatus.Text = message;
        }

        private void UpdateProgress(double value)
        {
             if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateProgress(value)));
                return;
            }
            progressBar.Value = Math.Min(100, Math.Max(0, (int)(value * 100)));
        }

        private async void btnDownload_Click(object sender, EventArgs e)
        {
            // Eğer indirme işlemi devam ediyorsa (cts doluysa), butona basıldığında iptal et.
            if (_cts != null)
            {
                _cts.Cancel();
                Log("İPTAL İSTEĞİ GÖNDERİLDİ...");
                btnDownload.Enabled = false; // Çift tıklamayı önle
                return;
            }

            string url = txtUrl.Text.Trim();
            bool isAudioOnly = chkAudioOnly.Checked;
            string selectedPath = txtPath.Text; // Seçilen yolu al

            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("Boş URL ile ne yapmamı bekliyorsun?", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isAudioOnly && !File.Exists(_ffmpegPath))
            {
                 MessageBox.Show("MP3 dönüştürme için ffmpeg.exe ŞART.\nLütfen indir ve uygulamanın yanına koy.", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                 return;
            }

            // UI Hazırlığı
            btnDownload.Text = "İPTAL ET"; // Butonu iptal moduna al
            txtUrl.Enabled = false;
            chkAudioOnly.Enabled = false;
            progressBar.Value = 0;
            txtLog.Clear();
            
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            try
            {
                // 1. Playlist mi kontrol et
                var playlistId = PlaylistId.TryParse(url);
                if (playlistId != null)
                {
                    Log("Playlist tespit edildi. Videolar listeleniyor...");
                    var playlist = await _youtube.Playlists.GetAsync(playlistId.Value, token);
                    Log($"Playlist: {playlist.Title}");
                    
                    var videos = await _youtube.Playlists.GetVideosAsync(playlistId.Value, token);
                    Log($"Toplam {videos.Count} video bulundu. Paralel indirme (Max: 5) başlıyor...");

                    // PARALEL İNDİRME (Maksimum 5 video aynı anda)
                    var options = new ParallelOptions 
                    { 
                        MaxDegreeOfParallelism = 5,
                        CancellationToken = token 
                    };
                    
                    int completedCount = 0;

                    // UI: Progress bar artık toplam video ilerlemesini gösterecek
                    await Parallel.ForEachAsync(videos, options, async (video, ct) =>
                    {
                        // UI thread'ini log ile boğmamak için sadece önemli durumlarda logla
                        // Playlist'ten gelen video nesnesinde Author bilgisi vardır
                        string author = video.Author.ChannelTitle;
                        await ProcessVideoAsync(video.Id, video.Title, author, isAudioOnly, isBatch: true, selectedPath, ct);
                        
                        // İlerleme çubuğunu güncelle (Thread-safe)
                        int current = System.Threading.Interlocked.Increment(ref completedCount);
                        UpdateProgress((double)current / videos.Count);
                        UpdateStatus($"İlerleme: {current}/{videos.Count} tamamlandı.");
                    });
                    
                    Log("Playlist indirme işlemi tamamlandı.");
                    MessageBox.Show($"Playlist bitti. {videos.Count} video denendi.", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // 2. Video mu kontrol et
                    var videoId = VideoId.TryParse(url);
                    if (videoId != null)
                    {
                        Log("Tekil video tespit edildi.");
                        var video = await _youtube.Videos.GetAsync(videoId.Value, token);
                        
                        // Tekil modda isBatch: false gönderiyoruz ki progress bar dosya yüzdesini göstersin
                        string author = video.Author.ChannelTitle;
                        await ProcessVideoAsync(video.Id, video.Title, author, isAudioOnly, isBatch: false, selectedPath, token);
                        
                        Log("İndirme tamamlandı.");
                        MessageBox.Show("Video indirildi.", "Sonuç", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        throw new ArgumentException("Verdiğin URL ne playlist ne de video. YouTube linki olduğuna emin misin?");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                Log("İŞLEM İPTAL EDİLDİ.");
                UpdateStatus("İptal edildi.");
                MessageBox.Show("İşlem kullanıcı tarafından iptal edildi.", "İptal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                Log($"KRİTİK HATA: {ex.Message}");
                MessageBox.Show($"Her şeyi berbat ettin:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Temizlik
                if (_cts != null)
                {
                    _cts.Dispose();
                    _cts = null;
                }

                btnDownload.Text = "İNDİR"; // Butonu eski haline getir
                btnDownload.Enabled = true;
                txtUrl.Enabled = true;
                chkAudioOnly.Enabled = true;
                UpdateStatus("Hazır.");
                progressBar.Value = 0;
            }
        }

        private async Task ProcessVideoAsync(VideoId videoId, string title, string author, bool isAudioOnly, bool isBatch, string basePath, CancellationToken cancellationToken)
        {
            try
            {
                // Batch modunda her video için "Analiz ediliyor" logu atmayalım, çok kirlilik olur.
                // Sadece başlarken ve biterken.
                
                // Dosya ismi temizleme: [Kanal Adı] - Video Başlığı
                string safeTitle = SanitizeFileName(title);
                string safeAuthor = SanitizeFileName(author);
                
                // Dosya adı formatı: [Kanal] - Başlık
                // Örnek: [Netd Müzik] - Şarkı Adı.mp3
                string fileNameBase = $"[{safeAuthor}] - {safeTitle}";

                string folderName = isAudioOnly ? "Youtube_MP3s_Real" : "Youtube_Videos";
                string outputDir = Path.Combine(basePath, folderName);
                
                if (!Directory.Exists(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                if (isAudioOnly)
                {
                    string filePath = Path.Combine(outputDir, $"{fileNameBase}.mp3");

                    if (File.Exists(filePath)) 
                    {
                        Log($"BİLGİ: {fileNameBase} zaten var, atlanıyor.");
                        return;
                    }

                    if(!isBatch) Log($"Dönüştürülüyor (MP3 320kbps): {title}");
                    
                    var progress = isBatch ? null : new Progress<double>(p => UpdateProgress(p));

                    // RETRY LOGIC (Yeniden Deneme Mekanizması)
                    int maxRetries = 3;
                    int currentRetry = 0;
                    bool success = false;

                    while (!success && currentRetry < maxRetries)
                    {
                        try
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            await _youtube.Videos.DownloadAsync(videoId, filePath, o => o
                                .SetContainer("mp3")
                                .SetPreset(ConversionPreset.UltraFast)
                                .SetFFmpegPath(_ffmpegPath),
                                progress,
                                cancellationToken
                            );
                            success = true;
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            currentRetry++;
                            if (currentRetry >= maxRetries) throw;

                            Log($"HATA (Deneme {currentRetry}/{maxRetries}): Bağlantı koptu veya hata oluştu. 5 saniye içinde tekrar denenecek... ({ex.Message})");
                            await Task.Delay(5000, cancellationToken);
                        }
                    }

                    Log($"TAMAMLANDI: {title}");
                }
                else
                {
                    // GÜNCELLEME: Artık Muxed (720p limitli) akış yerine Converter kullanıyoruz.
                    // Bu sayede 1080p, 2K, 4K videoları sesle birleştirip indirebiliriz.
                    
                    string filePath = Path.Combine(outputDir, $"{fileNameBase}.mp4"); // MP4 standart yapalım
                    
                    if (File.Exists(filePath)) 
                    {
                        Log($"BİLGİ: {fileNameBase} zaten var, atlanıyor.");
                        return;
                    }

                    if(!isBatch) Log($"İndiriliyor (En Yüksek Kalite): {title}");
                    
                    var progress = isBatch ? null : new Progress<double>(p => UpdateProgress(p));

                    // YoutubeExplode.Converter sihirbazlığı:
                    // Otomatik olarak en iyi ses ve en iyi görüntüyü indirip birleştirir.
                    // RETRY LOGIC (Yeniden Deneme Mekanizması) - Kurşun Geçirmezlik Katmanı
                    int maxRetries = 3;
                    int currentRetry = 0;
                    bool success = false;

                    while (!success && currentRetry < maxRetries)
                    {
                        try
                        {
                            cancellationToken.ThrowIfCancellationRequested(); // İptal edildiyse döngüden çık

                            await _youtube.Videos.DownloadAsync(videoId, filePath, o => o
                                .SetContainer("mp4")
                                .SetPreset(ConversionPreset.UltraFast)
                                .SetFFmpegPath(_ffmpegPath),
                                progress,
                                cancellationToken
                            );
                            success = true; // Hata almazsa başarılı
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            currentRetry++;
                            if (currentRetry >= maxRetries) throw; // Hakkımız bitti, hatayı fırlat

                            Log($"HATA (Deneme {currentRetry}/{maxRetries}): Bağlantı koptu veya hata oluştu. 5 saniye içinde tekrar denenecek... ({ex.Message})");
                            await Task.Delay(5000, cancellationToken); // 5 saniye bekle
                        }
                    }

                    Log($"TAMAMLANDI: {title}");
                }
            }
            catch (OperationCanceledException)
            {
                // İptal durumunda bu videoyu logla ama hatayı yutma ki üst katman da bilsin (isteğe bağlı)
                Log($"İPTAL EDİLDİ: {title}");
                throw; 
            }
            catch (Exception ex)
            {
                Log($"HATA: {title} işlenemedi. Sebep: {ex.Message}");
            }
        }

        private string SanitizeFileName(string name)
        {
            string invalidChars = System.Text.RegularExpressions.Regex.Escape(new string(Path.GetInvalidFileNameChars()));
            string invalidRegStr = string.Format(@"([{0}]*\.+$)|([{0}]+)", invalidChars);

            string safeName = System.Text.RegularExpressions.Regex.Replace(name, invalidRegStr, "_");
            
            // Dosya yolu çok uzun olmasın diye ismi kırp (maks 50 karakter güvenlidir)
            if (safeName.Length > 50)
            {
                safeName = safeName.Substring(0, 50);
            }
            
            return safeName;
        }
    }
}
