# CareerPilot -- AI Career & Talent Platform

## Claude için Ürün Gereksinimleri, Mimari Tasarım ve Uygulama Rehberi

**Belge amacı:** Bu dosya, Claude'in projeyi tek seferde kontrolsüz
biçimde üretmesi yerine, gereksinimleri anlayarak aşamalı, test
edilebilir ve yayınlanabilir şekilde geliştirmesi için ana proje
talimatıdır.

**Ürün adı:** CareerPilot\
**Ürün tanımı:** Bireysel iş arayanların kariyer ve başvuru süreçlerini
AI ile yönetebildiği; şirketlerin ve İK ekiplerinin aday havuzlarını, iş
ilanlarını ve aday değerlendirme süreçlerini AI destekli araçlarla
yönetebildiği çok kiracılı (multi-tenant) bir platform.

**Önemli çalışma ilkesi:** Bu belge bir başlangıç spesifikasyonudur.
Claude önce mevcut repository'yi, verilen ABP referans projelerini ve
geliştirme ortamını incelemeli; sonra bir uygulama planı sunmalı;
onaylanmış planı küçük ve doğrulanabilir adımlarla hayata geçirmelidir.
Referans projeler incelenmeden ABP mimarisi, modül isimleri,
namespace'ler, katmanlar veya kodlama standartları hakkında varsayım
yapılmamalıdır.

------------------------------------------------------------------------

# 1. Claude için çalışma talimatları

Bu bölüm proje boyunca geçerli ana talimatlardır.

## 1.1 İlk yapılacaklar

Kod yazmaya başlamadan önce:

1.  Mevcut repository'nin dosya ve klasör yapısını incele.
2.  Kullanıcının göstereceği ABP referans projelerini incele. Özellikle:
    -   Solution ve project organizasyonu
    -   ABP modül yapısı ve bağımlılıkları
    -   Domain, Application, Application.Contracts, EntityFrameworkCore,
        HttpApi ve HttpApi.Host ayrımı
    -   Entity, Aggregate Root, Repository, Domain Service ve Manager
        kullanımı
    -   DTO, AppService, permission ve authorization yaklaşımı
    -   EF Core mapping, migration ve seed mekanizması
    -   Exception, validation, localization ve result envelope
        standartları
    -   Multi-tenancy ve tenant izolasyonu
    -   Unit/integration test organizasyonu
    -   Configuration, secrets ve environment yönetimi
    -   Logging, background job ve event bus kullanımı
3.  Referans projedeki gerçek desenleri özetleyen
    `docs/REFERENCE_ARCHITECTURE.md` dosyasını oluştur.
4.  Bu ürün gereksinimlerini repository'nin gerçek durumuyla
    karşılaştır.
5.  `docs/IMPLEMENTATION_PLAN.md` dosyasında aşamaları, bağımlılıkları,
    riskleri ve kabul kriterlerini yaz.
6.  Eksik veya çelişkili gereksinimleri listele. Kritik bir belirsizlik
    yoksa makul varsayımları açıkça yazarak ilerle.
7.  Kullanıcı onayı olmadan büyük çaplı mimari değişiklik, framework
    yükseltmesi, paket değişimi veya referans mimariden sapma yapma.

## 1.2 Referans projelerin kullanımı

Kullanıcı bir veya daha fazla ABP referans projesi sağlayacaktır. Bu
projeler mimari ve kodlama standardı için birincil referanstır.

-   Önce referans projeyi oku; sonra yeni projeyi tasarla.
-   Referans projedeki namespace, klasörleme, modül bağımlılıkları, base
    class, repository ve AppService desenlerini mümkün olduğunca koru.
-   Referans projede bulunmayan bir desen gerekiyorsa önce mevcut
    standartlarla uyumlu çözüm ara.
-   Referans projeyi körü körüne kopyalama. Ürünün ihtiyacına uymayan
    modülleri, entity'leri veya gereksiz bağımlılıkları taşıma.
-   Referans projede eski .NET/ABP sürümü varsa yükseltmeyi
    kendiliğinden yapma. Mevcut hedef framework ve paket sürümlerini
    raporla; yükseltme ayrı karar olsun.
-   Birden fazla referans proje farklı desenler kullanıyorsa
    farklılıkları raporla ve birincil referansın hangisi olacağını sor.
-   Referans projelerden gerçek kodu, gizli bilgileri, bağlantı
    dizelerini veya kişisel verileri yeni projeye kopyalama.
-   Yeni kodda referans projedeki lisans ve telif koşullarına uy.

## 1.3 Claude'in kod üretme kuralları

-   Her aşamada önce ilgili dosyaları oku; sonra değişiklik yap.
-   Bir görevde gerekmeyen dosyalara dokunma.
-   Büyük dosya veya sınıflar üretmek yerine sorumlulukları ayır.
-   Derlenmeyen, test edilmeyen veya migration'ı doğrulanmayan işi
    tamamlandı olarak işaretleme.
-   Her anlamlı değişiklikten sonra ilgili testleri ve build'i çalıştır.
-   Hata alındığında hatayı gizleme; kök nedeni bul ve raporla.
-   TODO/FIXME ile temel işlevleri boş bırakma.
-   Mock/stub kullanılıyorsa bunun demo amaçlı olduğunu açıkça belirt.
-   API key, parola, connection string veya secret değerini kaynak koda
    yazma.
-   Sahte veri ve seed data yalnızca geliştirme/demo ortamında
    kullanılmalı.
-   Kullanıcıdan onay almadan mevcut veriyi silen komut, migration reset
    veya destructive script çalıştırma.
-   Her aşamanın sonunda değişen dosyaları, test sonuçlarını, bilinen
    eksikleri ve sıradaki adımı özetle.
-   Bir görevin kapsamı çok büyükse alt görevlere böl; tek seferde bütün
    ürünü üretmeye çalışma.

## 1.4 Dokümantasyon dosyaları

Proje içinde en az şu belgeler bulunsun:

-   `README.md` -- ürün tanımı, özellikler, hızlı başlangıç
-   `docs/PRODUCT_REQUIREMENTS.md` -- bu belgenin proje içi kopyası
-   `docs/REFERENCE_ARCHITECTURE.md` -- referans ABP projelerinden
    çıkarılan standartlar
-   `docs/IMPLEMENTATION_PLAN.md` -- aşamalar ve ilerleme
-   `docs/ARCHITECTURE.md` -- uygulamanın gerçek mimarisi
-   `docs/AI_DESIGN.md` -- model, RAG, embedding, prompt ve
    değerlendirme tasarımı
-   `docs/SECURITY.md` -- güvenlik ve veri gizliliği kararları
-   `docs/DEPLOYMENT.md` -- VPS ve production dağıtımı
-   `docs/API.md` -- önemli endpoint ve sözleşmeler
-   `docs/DECISIONS/` -- önemli mimari karar kayıtları (ADR)

Dokümanlar kodla birlikte güncel tutulmalı. Gerçekleşmemiş özellikleri
varmış gibi anlatma.

------------------------------------------------------------------------

# 2. Ürün vizyonu ve hedefler

CareerPilot, iki kullanıcı grubunu aynı ürün altında birleştirir:

1.  **Bireysel kullanıcı:** CV'sini, yetkinliklerini, kariyer
    hedeflerini, iş ilanlarını, başvurularını ve mülakat hazırlığını
    yönetir.
2.  **Şirket/İK kullanıcısı:** Şirket alanında iş ilanları açar, aday
    profillerini yönetir, CV havuzunda arama yapar, pozisyon-aday
    uyumunu kanıtlarıyla inceler ve mülakat hazırlığı yapar.

Platformun ayırt edici özelliği yalnızca metin üreten bir chatbot olması
değildir. Kullanıcı verisini yapılandıran, aranabilir hale getiren,
eşleştirme gerekçelerini açıklayan ve kullanıcının onaylayabildiği iş
akışları sunan bir kariyer/talent ürünüdür.

## 2.1 Ürün hedefleri

-   Bireysel kullanıcıların iş arama sürecini tek yerde yönetmesini
    sağlamak.
-   CV ve iş ilanlarını yapılandırılmış verilere dönüştürmek.
-   Semantik arama ve açıklanabilir eşleştirme sunmak.
-   Kişisel kariyer asistanı için RAG altyapısı kurmak.
-   Şirketlerin aday havuzunda doğal dille arama yapabilmesini sağlamak.
-   AI çıktılarının kalitesini ölçmek ve iyileştirmek için evaluation
    altyapısı oluşturmak.
-   Local LLM ve self-hosted AI yaklaşımını desteklemek.
-   Ürünü önce ücretsiz/demo kullanılabilir hale getirip ileride SaaS'a
    dönüştürülebilecek şekilde tasarlamak.

## 2.2 Ürün hedefi olmayanlar

İlk sürümde:

-   LinkedIn, Kariyer.net veya başka platformlardan izinsiz veri kazıma
    yapılmayacak.
-   Kullanıcı adına otomatik iş başvurusu gönderilmeyecek.
-   E-posta veya sosyal medya hesabına izinsiz erişilmeyecek.
-   AI, adayları otomatik reddetmeyecek veya işe alım kararı vermeyecek.
-   Kişilerin yaşı, cinsiyeti, fotoğrafı, etnik kökeni, dini, sağlık
    bilgisi, medeni durumu veya benzeri korunan/hassas özellikleri
    eşleştirme girdisi olmayacak.
-   Harici ücretli LLM API zorunlu olmayacak.
-   Fine-tuning MVP'nin çalışması için zorunlu olmayacak.

------------------------------------------------------------------------

# 3. Kullanıcı rolleri ve yetki modeli

## 3.1 Bireysel roller

-   `IndividualUser`: Kendi profilini, CV'lerini, iş ilanı kayıtlarını,
    başvurularını ve AI konuşmalarını yönetir.
-   `PlatformAdmin`: Platform genelindeki yönetim ve destek işlemlerini
    yürütür.

## 3.2 Şirket rolleri

Her şirket kendi tenant'ı olarak modellenmelidir. ABP referans
projesinin multi-tenancy yaklaşımı esas alınmalıdır.

-   `CompanyOwner`: Şirket profilini, üyeleri, rollerini ve şirket
    ayarlarını yönetir.
-   `Recruiter`: İş ilanı ve aday süreçlerini yönetir.
-   `HiringManager`: Kendisine yetki verilen pozisyon ve adayları
    görüntüler, değerlendirme notu ekler.
-   `CompanyViewer`: Sadece yetkili olduğu kayıtları görüntüler.

Bunlar başlangıç rol önerileridir. Referans projedeki permission/role
yaklaşımıyla uyumlu hale getirilmeli. Kod içinde rol adlarına göre
dağınık kontrol yapmak yerine permission tabanlı authorization tercih
edilmeli.

## 3.3 Veri izolasyonu

-   Bireysel kullanıcı yalnızca kendi kişisel verilerine erişebilir.
-   Şirket kullanıcısı yalnızca kendi tenant'ına ait şirket, ilan, aday
    ve değerlendirme verilerini görebilir.
-   Bir şirketin aday havuzu başka bir şirkete açılmamalıdır.
-   Bir aday birden fazla şirketin sistemine eklenmiş olabilir;
    şirketlerin aday kayıtları birbirinden izole olmalıdır.
-   Global platform yöneticisinin erişimi açık permission ve audit
    kurallarıyla sınırlandırılmalıdır.
-   Tenant ID yalnızca istemciden gelen değere güvenilerek
    belirlenmemeli; ABP'nin güvenilir tenant çözümleme mekanizması
    kullanılmalıdır.
-   AI servislerine gönderilen her işte tenant/user scope açıkça
    taşınmalı ve retrieval sorgularında zorunlu filtre olmalıdır.

------------------------------------------------------------------------

# 4. Ana modüller ve fonksiyonel gereksinimler

## 4.1 Kimlik, üyelik ve onboarding

-   E-posta/şifre ile kayıt ve giriş.
-   E-posta doğrulama ve parola sıfırlama.
-   Bireysel kullanıcı veya şirket hesabı olarak onboarding.
-   Şirket oluşturma ve şirket davet bağlantısı/e-posta akışı.
-   Kullanıcı profilinde ad, soyad, konum (isteğe bağlı), özet, kariyer
    hedefi ve tercih edilen çalışma biçimi.
-   İzinler, gizlilik bildirimi ve AI işleme bilgilendirmesi.
-   Kullanıcı hesabını devre dışı bırakma ve veri silme talebi akışı.

Kimlik yönetimi ABP referans projesinde kullanılan OpenIddict/Identity
çözümüyle uyumlu olmalıdır. Mevcut kimlik altyapısı incelenmeden ikinci
bir auth sistemi oluşturma.

## 4.2 CV yönetimi ve parsing

Bireysel kullanıcı:

-   PDF ve DOCX dosyası yükleyebilir.
-   Birden fazla CV sürümü saklayabilir.
-   CV'yi varsayılan CV olarak belirleyebilir.
-   AI tarafından çıkarılan alanları inceleyip düzeltebilir.
-   Parsing sonucunu onaylamadan profil bilgisi olarak
    kesinleştirmeyebilir.

Şirket/İK:

-   Aday CV'si yükleyebilir.
-   Adayın açık rızası veya şirketin uygun hukuki dayanağı olmadan CV
    verisi işlenmemelidir.
-   CV'den aday profili ve yetkinlikler çıkarılır.
-   İK uzmanı çıkarılan bilgileri düzeltebilir ve onaylayabilir.

CV parsing çıktısı aşağıdaki gibi yapılandırılmış olmalıdır:

``` json
{
  "fullName": "string|null",
  "headline": "string|null",
  "summary": "string|null",
  "location": "string|null",
  "experiences": [
    {
      "company": "string|null",
      "title": "string|null",
      "startDate": "YYYY-MM|null",
      "endDate": "YYYY-MM|null",
      "isCurrent": false,
      "description": "string",
      "skills": ["string"]
    }
  ],
  "education": [
    {
      "institution": "string|null",
      "degree": "string|null",
      "field": "string|null",
      "startDate": "YYYY-MM|null",
      "endDate": "YYYY-MM|null"
    }
  ],
  "skills": [
    {
      "name": "string",
      "category": "technical|language|tool|other",
      "evidence": "string|null",
      "confidence": 0.0
    }
  ],
  "languages": [
    {
      "name": "string",
      "level": "string|null"
    }
  ],
  "certifications": ["string"]
}
```

Kurallar:

-   LLM'nin uydurduğu şirket, tarih, diploma veya beceri gerçek kabul
    edilmemeli.
-   Kaynak metinde bulunmayan alanlar `null` veya boş liste olmalı.
-   Tarih ve süre hesapları deterministik kodla yapılmalı.
-   Parsing çıktısında mümkünse kaynak sayfa/bölüm veya metin aralığı
    tutulmalı.
-   JSON schema/Pydantic doğrulaması yapılmalı; hatalı çıktı kontrollü
    şekilde yeniden istenmeli veya hata durumuna alınmalı.
-   Dosyanın orijinali ile çıkarılmış metin ve parsing sonucu ayrı
    saklanmalı.

## 4.3 Bireysel kariyer profili

-   Kullanıcı yetkinliklerini, deneyimlerini ve eğitim bilgilerini
    düzenler.
-   Kullanıcı kariyer hedefi ve hedef pozisyonları tanımlar.
-   İstediği lokasyon, uzaktan/hibrit/ofis tercihleri ve çalışma türünü
    belirtebilir.
-   CV'den gelen bilgiler kullanıcı tarafından onaylanabilir.
-   AI tarafından önerilen beceriler otomatik ve sessizce profile
    eklenmemeli; kullanıcı onayı istenmeli.

## 4.4 İş ilanı yönetimi

İlan kaynağı:

-   Bireysel kullanıcı ilanı manuel ekleyebilir veya metin/URL üzerinden
    içeriği kendisi sağlayabilir.
-   Şirket kullanıcısı kendi tenant'ında ilan oluşturabilir,
    düzenleyebilir, yayınlayabilir, kapatabilir.
-   Harici URL'den içerik alınacaksa yalnızca izin verilen, hukuka uygun
    yöntem kullanılmalı; CAPTCHA veya erişim kontrolleri aşılmamalı.
-   MVP'de URL'den scraping yerine ilan metnini yapıştırma/yükleme
    yeterlidir.

İlan alanları:

-   Pozisyon adı
-   Şirket
-   Açıklama
-   Zorunlu yetkinlikler
-   Tercih edilen yetkinlikler
-   Deneyim aralığı
-   Lokasyon ve çalışma biçimi
-   Çalışma türü
-   Dil gereksinimleri
-   Yayın ve kapanış tarihi
-   İlan durumu

İlan metninden yetkinlik çıkarımı yapılabilir; ancak kullanıcı
tarafından düzenlenip onaylanmalıdır.

## 4.5 CV -- iş ilanı eşleştirme

Eşleştirme yalnızca embedding benzerliğine indirgenmemelidir.

Önerilen hibrit yaklaşım:

1.  CV ve ilanlardan yapılandırılmış yetkinlikleri çıkar.
2.  Yetkinlik adlarını normalize et (ör. `.NET Core`, `ASP.NET Core`,
    `ASP.NET` ilişkisini kontrollü sözlükle yönet).
3.  Zorunlu ve tercih edilen kriterleri ayır.
4.  Embedding tabanlı semantik benzerlik hesapla.
5.  Deneyim, lokasyon, çalışma biçimi gibi uygun ve kullanıcı tarafından
    sağlanmış kriterleri ayrı değerlendir.
6.  Her eşleşme için kaynak kanıt göster.
7.  Sonuçları açıklanabilir bir rapor olarak sun.

Örnek çıktı:

``` json
{
  "overallMatch": 78,
  "matchedSkills": [
    {
      "requiredSkill": "ASP.NET Core",
      "candidateEvidence": "Experience description from PITON TECHNOLOGY",
      "matchType": "direct",
      "confidence": 0.94
    }
  ],
  "missingSkills": ["Kubernetes"],
  "relatedSkills": [
    {
      "requiredSkill": "Azure",
      "candidateSkill": "Docker",
      "explanation": "Related infrastructure experience, but not equivalent"
    }
  ],
  "unknownRequirements": ["5+ years experience"],
  "summary": "..."
}
```

Bu JSON yalnızca şema örneğidir. Puanlama formülü ve ağırlıklar sabit
gerçek gibi sunulmamalı; konfigüre edilebilir ve test edilmiş olmalıdır.

Önemli kurallar:

-   Eşleşme puanı işe alım kararı değildir.
-   Eksik bilgi, becerinin olmadığı anlamına gelmez;
    `unknown/unverified` ayrımı yapılmalı.
-   İlişkili beceri, doğrudan eşdeğer beceri olarak gösterilmemeli.
-   Her iddianın CV/ilan metninde kanıtı olmalı.
-   Skorun nasıl hesaplandığı kullanıcıya açıklanmalı.
-   Yaş, cinsiyet, fotoğraf, isim, etnik köken, din, sağlık, medeni
    durum gibi özellikler skora dahil edilmemeli.
-   CV'deki kişisel veriler mümkün olduğunca eşleştirme aşamasında
    maskelenmeli veya kullanılmamalı.

## 4.6 Başvuru takip sistemi

Bireysel kullanıcı:

-   İlanı başvuru listesine ekleyebilir.
-   Başvuru tarihi, kaynak, pozisyon, şirket, bağlantı ve not tutabilir.
-   Aşamalar: `Saved`, `Applied`, `Assessment`, `Interview`, `Offer`,
    `Rejected`, `Withdrawn`.
-   Her aşama değişimi tarihçeye yazılmalı.
-   Kullanıcı mülakat notu ve takip tarihi ekleyebilmeli.
-   Dashboard başvuru sayılarını ve aşama dağılımını göstermeli.

İlk sürümde e-posta kutusunu otomatik tarama veya harici platformlardan
otomatik başvuru durumu çekme yapılmayacak.

## 4.7 AI Kariyer Asistanı (RAG)

Kullanıcının kendi onaylı kariyer bilgileri ve yüklediği dokümanları
üzerinden cevap veren asistan.

Kullanabileceği kaynaklar:

-   Onaylanmış CV bilgileri
-   Kullanıcının kariyer hedefleri
-   Kullanıcının eklediği iş ilanları
-   Kullanıcının eklediği notlar ve mülakat hazırlık dokümanları
-   Kullanıcının açıkça eklediği diğer dokümanlar

Örnek sorular:

-   "Bu ilana göre CV'mde hangi deneyimleri öne çıkarmalıyım?"
-   "RabbitMQ deneyimimi bu pozisyon için nasıl anlatabilirim?"
-   "Son 10 başvurumda hangi pozisyonlar öne çıkıyor?"
-   "Bu mülakata hazırlanmak için hangi konuları tekrar etmeliyim?"

RAG gereksinimleri:

-   Her chunk için tenant/user/document erişim scope'u tutulmalı.
-   Retrieval sırasında kullanıcı/tenant filtreleri zorunlu olmalı.
-   Yanıtlarda kaynak doküman, sayfa/bölüm veya ilgili kayıt referansı
    gösterilmeli.
-   Kaynaklarda cevap yoksa model bunu açıkça söylemeli.
-   Kullanıcı verisi başka kullanıcının prompt'una veya retrieval
    sonucuna karışmamalı.
-   Prompt injection içeren dokümanlar talimat olarak çalıştırılmamalı;
    doküman içeriği güvenilmeyen veri kabul edilmeli.
-   Konuşma geçmişi sınırlı ve kontrollü tutulmalı; tüm geçmişi her
    prompt'a ekleme.
-   Kullanıcı konuşmaları silebilmeli.

## 4.8 TalentMatch -- İK aday yönetimi

-   Şirket tenant'ı kendi aday havuzunu oluşturur.
-   Adaylar manuel oluşturulabilir veya CV'den içe aktarılabilir.
-   Aday kaydı ile CV dosyası ve parsing sürümleri ilişkilendirilir.
-   İK uzmanı aday notu, etiket ve süreç durumu ekleyebilir.
-   Pozisyon açıp aday havuzunda arama yapabilir.
-   Doğal dil sorgusu yapılandırılmış filtre + semantik arama
    kombinasyonuna dönüştürülür.
-   Sonuçlarda neden eşleştiği, hangi CV kanıtına dayandığı ve hangi
    gereksinimlerin doğrulanmadığı gösterilir.
-   Adaylar pozisyon pipeline'ına eklenebilir.
-   Değerlendirme notları kimin tarafından, ne zaman eklendiğiyle audit
    edilmelidir.
-   Bir tenant'ın adayları başka tenant'a görünmemelidir.

Aday arama örneği: "En az iki yıl backend geliştirme deneyimi, C#/.NET,
PostgreSQL ve RabbitMQ bilgisi olan; tercihen Eskişehir veya uzaktan
çalışabilecek adayları bul."

Sorgu işleme:

1.  İstekten filtreleri çıkar.
2.  Kullanıcının tenant permission'ını doğrula.
3.  Yapılandırılmış filtreleri uygula.
4.  Semantik arama yap.
5.  Sonuçları kanıt ve belirsizlikle birlikte getir.
6.  İK kullanıcısına sonucun nasıl oluştuğunu açıkla.

MVP'de gelişmiş aday sıralaması yerine filtrelenebilir, kanıt gösteren
arama önceliklidir.

## 4.9 Mülakat hazırlığı ve simülasyonu

Bireysel kullanıcı:

-   Hedef ilan veya pozisyon seçer.
-   AI pozisyona özel soru seti üretir.
-   Kullanıcı yazılı cevap verir.
-   AI cevap için açıklık, teknik doğruluk, örnek kullanımı ve
    yapılandırma açısından geri bildirim verir.
-   Cevapların eksik yönleri ve çalışma önerileri gösterilir.
-   Kullanıcı geçmiş oturumları ve ilerlemesini görür.

İK:

-   Pozisyon ve yetkinliklere göre soru havuzu oluşturur.
-   Görüşme için yapılandırılmış değerlendirme formu üretir.
-   İnsan görüşmecinin notlarını düzenlemesine yardımcı olur.

İlk sürümde sesli/video mülakat zorunlu değildir. Önce metin tabanlı
akış tamamlanmalıdır. Ses özellikleri ayrı fazdır.

------------------------------------------------------------------------

# 5. AI ve local model mimarisi

## 5.1 Temel ilke

Ürün harici ücretli LLM API'lerine bağımlı olmamalıdır. İlk hedef
local/self-hosted inference'tır.

AI sağlayıcısı soyutlanmalıdır. Uygulama doğrudan belirli bir model
adına veya Ollama'ya sıkı bağlanmamalıdır.

Önerilen sağlayıcı arayüzleri:

-   `IChatCompletionProvider`
-   `IEmbeddingProvider`
-   `IDocumentParser`
-   `IReranker` (ilk sürümde opsiyonel)
-   `IAiEvaluationService`

Python AI servisi FastAPI ile geliştirilebilir. .NET backend AI
servisine HTTP üzerinden erişebilir. Servis sözleşmeleri Pydantic
modelleri ve OpenAPI ile tanımlanmalı; .NET tarafında typed client
kullanılmalıdır.

## 5.2 Model seçimi

Donanım kısıtları nedeniyle küçük quantized modellerle başlanmalıdır.

Geliştirme makinesi: - Windows - 16 GB RAM - NVIDIA GTX 1650, 4 GB
VRAM - Intel Core i5-11400H

Bu donanım büyük modelleri rahatça çalıştırmak için yeterli
varsayılmamalıdır. İlk denemeler düşük parametreli, quantized modellerle
ve tek eşzamanlı istekle yapılmalıdır. GPU offload ve hız gerçek ortamda
ölçülmelidir.

Model seçimi Claude tarafından doğrulanmadan sabitlenmemelidir. Güncel
Ollama model etiketi, lisans, quantization, RAM/VRAM ihtiyacı ve Türkçe
çıktı kalitesi test edilmelidir.

İlk model değerlendirme görevleri:

-   CV'den JSON çıkarma
-   Türkçe iş ilanı gereksinim çıkarma
-   Türkçe RAG soru-cevap
-   Kısa ve uzun bağlam davranışı
-   JSON schema uyumu
-   Hallucination / kaynak dışı iddia
-   Ortalama yanıt süresi ve token/saniye

## 5.3 Embedding

Embedding modeli LLM'den bağımsız seçilmelidir. Türkçe ve çok dilli
metinlerde çalışan, CPU üzerinde makul hızda inference verebilen küçük
bir model tercih edilmelidir.

Örnek aday: multilingual E5 ailesinin küçük modelleri. Seçilen modelin
lisansı, boyutu, vektör boyutu, maksimum token sınırı ve gerekli
query/passage prefix davranışı doğrulanmalıdır.

Embedding metinleri oluşturulurken:

-   CV'nin tamamını tek vektöre dönüştürmek yerine deneyim, proje ve
    beceri bölümleri ayrı ele alınmalı.
-   İş ilanı gereksinimleri ayrı chunk/record olmalı.
-   Model token sınırı aşılmamalı.
-   Aynı modelin aynı sürümü indeksleme ve sorgulamada kullanılmalı.
-   Model değişiminde embedding versiyonu tutulmalı ve yeniden
    indeksleme planı olmalı.

## 5.4 RAG pipeline

Önerilen pipeline:

1.  Dosya yükleme ve güvenlik kontrolü
2.  MIME/type doğrulama, boyut limiti ve zararlı dosya kontrolü
3.  Metin çıkarımı (PDF/DOCX)
4.  Metin temizleme ve bölümleme
5.  Metadata ve erişim scope'u ekleme
6.  Embedding üretme
7.  PostgreSQL/pgvector'a yazma
8.  Kullanıcı sorusunu embedding'e dönüştürme
9.  Tenant/user filtreli retrieval
10. İlgili chunk'ları prompt'a ekleme
11. Local LLM ile cevap üretme
12. Kaynakları cevapla ilişkilendirme
13. Yanıtı ve latency/usage metriklerini kaydetme

Chunking sabit ve evrensel bir sayı olarak kodlanmamalı. İlk deneylerde
yaklaşık 300--500 token aralığı denenebilir; gerçek embedding modelinin
token sınırı ve doküman yapısı esas alınmalıdır. Başlık ve bölüm bağlamı
chunk metadata'sında korunmalıdır.

## 5.5 Fine-tuning / LoRA

Fine-tuning ilk MVP'nin ön koşulu değildir.

Önce: - İyi prompt ve JSON schema - Deterministik validation - RAG -
Evaluation dataset - Baseline model ölçümü

kurulmalıdır.

Daha sonra belirli ve tekrarlanan hata türleri tespit edilirse
LoRA/QLoRA deneyi yapılabilir. GTX 1650 4 GB VRAM üzerinde fine-tuning
yapılabileceği varsayılmamalı. Veri hazırlama yerel ortamda yapılabilir;
eğitim için gerekirse kısa süreli GPU kiralama değerlendirilebilir.
Harici ücretli inference API'si ürünün çalışma gereksinimi haline
getirilmemelidir.

Fine-tuning için hassas kişisel veriler içeren gerçek CV'ler izinsiz
kullanılmamalı. Sentetik veya açık lisanslı/izinli veri kullanılmalı.

## 5.6 AI evaluation

AI özellikleri için test veri seti ve ölçüm altyapısı oluşturulmalı.

Ölçümler: - CV parsing alan doğruluğu - JSON schema geçerlilik oranı -
RAG retrieval precision/recall için küçük etiketli test seti -
Cevapların kaynakla desteklenme oranı - Kaynak dışı iddia oranı -
Matching için uzman tarafından etiketlenmiş örnekler üzerinde
precision/recall - Ortalama ve p95 latency - Model hata ve timeout oranı

LLM-as-a-judge tek başına doğruluk kanıtı olarak kullanılmamalı; mümkün
olduğunda deterministik kontroller ve insan etiketli örneklerle
desteklenmelidir.

------------------------------------------------------------------------

# 6. Önerilen teknoloji yığını

Aşağıdaki liste başlangıç önerisidir; ABP referans projedeki gerçek
sürüm ve standartlar incelendikten sonra netleştirilmelidir.

## Backend

-   .NET 10 (referans proje ve paket uyumluluğu doğrulanırsa)
-   ABP Framework
-   C#
-   Entity Framework Core
-   PostgreSQL
-   pgvector
-   OpenIddict/ABP Identity (referans mimariye göre)
-   SignalR (ilerleme ve canlı bildirim gerekiyorsa)
-   Background Jobs (ABP'nin mevcut altyapısı veya uygun job sistemi)

## AI Service

-   Python 3.x (desteklenen güncel sürüm)
-   FastAPI
-   Pydantic
-   Ollama veya llama.cpp tabanlı local inference
-   Sentence Transformers veya uyumlu embedding runtime
-   PDF/DOCX extraction kütüphaneleri
-   pytest

## Frontend

-   Next.js
-   TypeScript
-   React
-   Tailwind CSS
-   Erişilebilir, responsive component sistemi
-   API client OpenAPI üzerinden üretilebilir

## Storage / Infrastructure

-   PostgreSQL + pgvector
-   S3-compatible object storage (MinIO; VPS kaynaklarına göre)
-   Redis yalnızca gerçek cache/coordination ihtiyacı oluştuğunda
-   Docker Compose
-   Nginx veya Caddy reverse proxy
-   TLS
-   Structured logging

İlk MVP'de Elasticsearch, RabbitMQ ve çok sayıda mikroservis zorunlu
değildir. Kullanıcının ABP deneyimi olsa bile gereksiz dağıtık mimariyle
MVP'yi ağırlaştırma. Modüler monolith yaklaşımıyla başla; AI servisini
ayrı runtime ihtiyacı nedeniyle ayrı tut.

------------------------------------------------------------------------

# 7. Mimari sınırlar ve sorumluluklar

## 7.1 .NET backend sorumlulukları

-   Kimlik ve yetkilendirme
-   Bireysel kullanıcı ve şirket profilleri
-   Tenant yönetimi
-   İş ilanları
-   CV metadata ve dosya kayıtları
-   Aday kayıtları
-   Başvuru takip
-   Mülakat oturumları
-   AI job orchestration
-   AI servis çağrıları
-   Bildirimler
-   Audit ve kullanıcı izinleri

## 7.2 Python AI servis sorumlulukları

-   Doküman metin çıkarımı (gerekirse)
-   CV parsing
-   İş ilanı gereksinim çıkarımı
-   Embedding üretimi
-   RAG retrieval ve generation
-   Semantic matching yardımcı işlemleri
-   Prompt ve output validation
-   Model health ve metrics
-   AI evaluation görevleri

İş kuralları ve kalıcı domain sahipliği .NET tarafında kalmalı. Python
servisi doğrudan ana veritabanında rastgele CRUD yapmamalı. Tercihen
.NET tarafından gerekli içerik ve yetki scope'u ile çağrılmalı; AI
sonuçları .NET tarafından doğrulanıp kaydedilmelidir. Vektör indeksinin
nerede tutulacağı açıkça tasarlanmalı; pgvector kullanılacaksa erişim ve
tenant filtreleri tek bir kontrollü repository/adapter üzerinden
uygulanmalıdır.

## 7.3 Modüler monolith önerisi

ABP referans mimarisi izin veriyorsa aşağıdaki modül sınırları
düşünülebilir:

-   `CareerPilot.Identity` -- mevcut ABP Identity ile uyumlu; ayrı modül
    yalnızca gerçekten gerekiyorsa
-   `CareerPilot.Users` -- bireysel profiller
-   `CareerPilot.Companies` -- şirket ve tenant ilişkileri
-   `CareerPilot.Documents` -- CV ve doküman metadata
-   `CareerPilot.Jobs` -- iş ilanları
-   `CareerPilot.Candidates` -- şirket aday havuzu
-   `CareerPilot.Applications` -- bireysel başvurular ve pipeline
-   `CareerPilot.Interviews` -- mülakat oturumları
-   `CareerPilot.AI` -- AI istekleri, sonuçları, provider abstraction ve
    orchestration

Bunlar öneri isimleridir; referans solution'ın naming ve module
conventions'ına göre değiştirilebilir. Her modül için gereksiz ayrı
database veya ayrı deployable service oluşturma.

------------------------------------------------------------------------

# 8. Veri modeli -- kavramsal taslak

Nihai entity tasarımı referans ABP projesinin Domain Driven Design
kurallarına göre yapılmalıdır. Aşağıdaki liste başlangıç kavramlarıdır;
her kavramı otomatik olarak entity yapma.

## Temel varlıklar

-   `IndividualProfile`
-   `CompanyProfile`
-   `CompanyMembership`
-   `Resume`
-   `ResumeVersion`
-   `ParsedResume`
-   `Candidate`
-   `CandidateResume`
-   `JobPosting`
-   `JobRequirement`
-   `Skill`
-   `CandidateSkill`
-   `Application`
-   `ApplicationStageHistory`
-   `InterviewSession`
-   `InterviewQuestion`
-   `InterviewAnswer`
-   `InterviewFeedback`
-   `CareerConversation`
-   `CareerMessage`
-   `Document`
-   `DocumentChunk` (pgvector stratejisine göre)
-   `AiTask`
-   `AiEvaluation`
-   `ConsentRecord`
-   `AuditRecord` (ABP audit mekanizması yeterliyse tekrar oluşturma)

## Modelleme kuralları

-   Aggregate sınırlarını gerçek tutarlılık ihtiyaçlarına göre belirle.
-   Her tabloya otomatik olarak repository açma; referans mimarinin
    repository yaklaşımını izle.
-   Entity'lerde LLM prompt veya büyük metinleri gereksiz yere tekrar
    saklama.
-   Dosyanın binary içeriğini PostgreSQL'e koymak yerine object storage
    kullan.
-   Dosya metadata, hash, content type, boyut, storage key ve processing
    status sakla.
-   Tarihleri UTC sakla.
-   Soft delete ve audit davranışlarını ABP referans mimarisine göre
    uygula.
-   Tenant-owned entity'lerde tenant izolasyonunu enforce et.
-   Kullanıcıya ait kişisel veri ve şirket aday verisi farklı erişim
    scope'larına sahip olmalı.
-   Vektör kaydında `tenant_id`, `owner_user_id`, `document_id`,
    `chunk_id`, `embedding_model`, `embedding_version` gibi
    filtre/izleme metadata'sı tasarla.
-   JSON alanı kullanılıyorsa sorgulanabilirlik ve schema version
    ihtiyacını değerlendir.

------------------------------------------------------------------------

# 9. API ve asenkron işlem yaklaşımı

API tasarımı ABP Application Service ve DTO standardına uymalıdır. REST
endpoint'lerini gelişigüzel controller'lara yığma.

Örnek işlev grupları:

-   Profile: profil görüntüleme/güncelleme
-   Resume: yükleme, listeleme, parsing başlatma, parsing sonucunu
    onaylama
-   JobPosting: ilan CRUD ve ilan metninden gereksinim çıkarımı
-   Matching: CV--ilan eşleştirmesi
-   Application: başvuru CRUD ve aşama geçmişi
-   CareerAssistant: konuşma başlatma, mesaj gönderme, geçmiş listeleme
-   Company: şirket ve üyelik yönetimi
-   Candidate: aday ekleme, CV işleme, aday arama
-   Interview: oturum, soru ve cevap yönetimi

Uzun süren AI görevlerinde HTTP request açık tutulmamalı. Başlangıçta
ABP background job veya referans projedeki job yaklaşımı kullanılabilir.

Örnek akış:

1.  API isteği doğrulanır.
2.  `AiTask` kaydı oluşturulur.
3.  Background job tetiklenir.
4.  AI servisi çağrılır.
5.  Sonuç schema ve business rule kontrollerinden geçirilir.
6.  Sonuç kaydedilir.
7.  SignalR veya polling ile istemciye durum bildirilir.

AI job durumları: - `Queued` - `Processing` - `Completed` - `Failed` -
`Cancelled`

Idempotency ve retry politikası tasarlanmalı. Aynı dosya veya istek
yanlışlıkla birden fazla kez işlenmemeli.

------------------------------------------------------------------------

# 10. Güvenlik, gizlilik ve etik

Bu platform CV, iletişim bilgileri, kariyer geçmişi ve aday
değerlendirmeleri gibi kişisel veriler işleyebilir. Güvenlik MVP'nin
parçasıdır.

-   KVKK ve ilgili veri koruma gereklilikleri için hukuki değerlendirme
    yapılmalı; uygulama tek başına hukuki uyumluluk garantisi vermez.
-   Açık rıza gereken senaryolar ve işleme amaçları ayrıştırılmalı.
-   Kullanıcıya verisinin hangi amaçla işlendiği açıklanmalı.
-   Veri minimizasyonu uygulanmalı.
-   Kullanıcı verileri varsayılan olarak model eğitimi için
    kullanılmamalı.
-   Şirket tenant'ları arasında veri izolasyonu test edilmeli.
-   Dosya indirme URL'leri kısa süreli ve yetkili olmalı.
-   Upload boyutu ve dosya türü sınırlandırılmalı.
-   Dosya isimleri doğrudan filesystem path olarak kullanılmamalı.
-   Prompt injection ve kötü amaçlı doküman içeriğine karşı savunma
    olmalı.
-   AI servislerine gönderilen metinlerde gereksiz PII maskelenmeli.
-   Secret değerleri environment/secret store üzerinden sağlanmalı.
-   Rate limiting ve abuse koruması olmalı.
-   Hassas işlemler audit edilmeli.
-   Loglara CV metni, parola, token veya gereksiz kişisel veri
    yazılmamalı.
-   AI sonucu kullanıcı tarafından düzenlenebilir ve itiraz edilebilir
    olmalı.
-   İşe alım kararı tamamen AI'ya bırakılmamalı.

------------------------------------------------------------------------

# 11. UI/UX kapsamı

Arayüz modern, sade, profesyonel ve responsive olmalı. Masaüstü deneyimi
öncelikli olsa da mobil ekranlarda kullanılabilir olmalı.

## 11.1 Genel

-   Giriş/kayıt
-   Onboarding
-   Rol ve tenant bağlamına göre navigasyon
-   Profil ve hesap ayarları
-   Bildirimler
-   Loading, empty, error ve success state'leri
-   Form validasyonları
-   Erişilebilirlik ve klavye navigasyonu
-   Türkçe ilk dil; altyapı localization'a hazır olmalı

## 11.2 Bireysel dashboard

-   Profil/CV tamamlanma durumu
-   Aktif başvuru sayısı
-   Yaklaşan mülakatlar
-   Son eşleştirme sonuçları
-   Son AI önerileri
-   Hızlı aksiyonlar

## 11.3 CV ekranları

-   CV listesi ve sürümleri
-   Upload alanı
-   Parsing durum göstergesi
-   Çıkarılan alanların düzenlenebilir formu
-   Onayla/yeniden işle aksiyonları
-   Dosya önizleme veya indirme

## 11.4 İş ilanı ve eşleştirme ekranları

-   İlan listesi
-   İlan detayları
-   CV seçerek eşleştirme başlatma
-   Match score yanında gerekçe ve kanıtlar
-   Eksik/karşılanmayan/bilinmeyen gereksinim ayrımı
-   İlanı başvuru listesine ekleme

## 11.5 Kariyer asistanı

-   Chat arayüzü
-   Kaynak gösterimi
-   Kaynak dokümana gitme
-   Konuşma geçmişi
-   Yeni konuşma ve silme
-   AI yanıtı için hata/yeniden dene durumu
-   Model yanıtı hazırlanırken progress göstergesi

## 11.6 İK dashboard

-   Açık pozisyonlar
-   Aday sayısı
-   Pozisyon başına aday pipeline özeti
-   Son eklenen adaylar
-   Son aramalar
-   İşlem gerektiren görevler

## 11.7 Aday arama

-   Doğal dil arama kutusu
-   Filtreler
-   Sonuç listesi
-   Kanıta dayalı eşleşme özeti
-   Aday profil detayları
-   Pozisyona ekleme
-   İK notları ve audit geçmişi

UI, AI skorlarını kesin doğruluk veya bilimsel ölçüm gibi sunmamalı.
Skorun yaklaşık bir yardımcı sinyal olduğu açıkça belirtilmeli.

------------------------------------------------------------------------

# 12. MVP kapsamı ve fazlar

İki tarafı da kapsayan ürün hedeflense de ilk sürümde her özelliği aynı
anda tamamlamaya çalışma.

## Faz 0 -- Repository ve mimari keşif

Çıktılar: - Referans ABP projelerinin analizi -
`REFERENCE_ARCHITECTURE.md` - Solution ve paket sürüm raporu - Önerilen
modül yapısı - Risk ve açık karar listesi - Uygulama planı

Kabul kriteri: - Claude gerçek referans desenlerini gösterebilmeli. -
Yeni solution yapısı kullanıcı tarafından onaylanmalı. - Framework
sürümü ve paketler varsayımla seçilmemeli.

## Faz 1 -- Temel platform

-   ABP backend başlangıcı
-   Next.js frontend başlangıcı
-   Python AI service başlangıcı
-   Auth ve kullanıcı profili
-   Şirket/tenant temel modeli
-   Permission yapısı
-   Docker Compose development ortamı
-   Health checks
-   CI/build/test başlangıcı

Kabul kriteri: - Kullanıcı kayıt/giriş yapabilir. - Bireysel ve şirket
onboarding akışı çalışır. - Şirket tenant verisi birbirinden izoledir. -
Frontend backend'e güvenli şekilde bağlanır. - Tüm servisler local
development ortamında başlatılabilir.

## Faz 2 -- CV ve ilan yönetimi

-   CV upload
-   Dosya metadata ve storage
-   PDF/DOCX metin çıkarımı
-   CV parsing
-   Parsing sonucunu kullanıcıya gösterme ve onaylatma
-   İlan oluşturma/yapıştırma
-   İlan gereksinimi çıkarımı ve onaylama

Kabul kriteri: - CV yüklenir ve güvenli saklanır. - Parsing hatası
kullanıcıya anlaşılır gösterilir. - Kaynakta olmayan bilgi uydurulmaz. -
Kullanıcı parsing sonucunu düzenleyip onaylayabilir. - Şirket ve
bireysel veriler doğru scope'ta kalır.

## Faz 3 -- Embedding ve eşleştirme

-   Embedding provider
-   pgvector
-   CV ve ilan embedding pipeline
-   Hibrit matching
-   Açıklanabilir eşleşme
-   Eşleştirme evaluation dataset'i

Kabul kriteri: - Aynı örnek veri setinde tekrar edilebilir sonuç
alınır. - Match gerekçeleri kanıtlarla gösterilir. - Bilinmeyen
kriterler eksik kriterden ayrılır. - Tenant filtreleri retrieval'da test
edilir.

## Faz 4 -- Bireysel CareerPilot

-   Başvuru takip
-   Kariyer dashboard
-   RAG kariyer asistanı
-   Kaynaklı cevaplar
-   Mülakat soru üretimi ve yazılı simülasyon

Kabul kriteri: - Kullanıcı başvurularını yönetebilir. - Kariyer asistanı
yalnızca erişebildiği kaynakları kullanır. - Cevaplarda kaynaklar
gösterilir. - Kaynakta bilgi yoksa bunu belirtir.

## Faz 5 -- TalentMatch

-   Şirket aday havuzu
-   CV'den aday ekleme
-   Doğal dil aday arama
-   Pozisyona aday ekleme
-   Pipeline ve İK notları
-   Mülakat değerlendirme formu

Kabul kriteri: - İK yalnızca kendi tenant'ındaki adayları görür. - Arama
sonuçlarında kanıt ve belirsizlik gösterilir. - AI otomatik eleme/ret
kararı vermez. - İnsan değerlendirme ve audit geçmişi korunur.

## Faz 6 -- AI kalite ve iyileştirme

-   Evaluation dashboard
-   Model/provider karşılaştırma
-   Prompt versiyonlama
-   Regression test seti
-   LoRA/fine-tuning araştırma deneyi
-   Hata analizi ve iyileştirme

Kabul kriteri: - AI kalitesi ölçülebilir. - Model değişikliği
öncesi/sonrası karşılaştırılabilir. - Fine-tuning yalnızca ölçülmüş bir
ihtiyaca dayanır.

## Faz 7 -- Production ve yayın

-   Production Docker Compose
-   Reverse proxy
-   TLS
-   Backup/restore
-   Monitoring ve loglama
-   Rate limiting
-   Demo seed data
-   Kullanım ve gizlilik metinleri
-   Deployment dokümantasyonu

Kabul kriteri: - Temiz ortamda deployment tekrarlanabilir. - Backup'tan
geri dönüş test edilmiştir. - Secret değerleri repository'de değildir. -
Demo hesapları ve demo verileri açıkça etiketlenmiştir. - Servis sağlık
kontrolleri çalışır.

------------------------------------------------------------------------

# 13. Donanım ve deployment stratejisi

Mevcut geliştirme bilgisayarı: - 16 GB RAM - GTX 1650 4 GB VRAM - Intel
Core i5-11400H

Kullanıcının ayrıca en az 8 GB RAM sınıfında bir VPS'i bulunmaktadır;
kesin CPU, disk ve işletim sistemi özellikleri deployment öncesinde
öğrenilmelidir.

Önemli gerçekler:

-   8 GB RAM'li VPS'in aynı anda .NET, Next.js, PostgreSQL, object
    storage ve LLM çalıştırmaya yeterli olduğu varsayılmamalı.
-   Modelin disk boyutu, inference sırasında gereken RAM/VRAM ile aynı
    şey değildir.
-   Geliştirme bilgisayarındaki local model, bilgisayar kapalıyken
    public VPS'teki kullanıcılar tarafından kullanılamaz.
-   Public demo için model VPS üzerinde çalışmalı, ayrı bir inference
    sunucusu kullanılmalı veya AI özelliği kontrollü demo modunda
    sunulmalıdır.
-   İlk yayın için AI inference ve uygulama servislerini ayırmak
    gerekebilir.
-   Model concurrency, context length ve token generation limiti
    konfigüre edilebilir olmalı.
-   Tek kullanıcı/tek istekle benchmark yapmadan yüksek performans
    iddiası verilmemeli.
-   CPU inference için küçük quantized model ve sınırlı concurrency
    denenebilir.
-   GPU kiralama yalnızca deneysel fine-tuning gibi kısa süreli işler
    için değerlendirilebilir; ürünün sürekli çalışması ücretli harici
    LLM API'sine bağlı olmamalı.

Deployment öncesinde Claude şu bilgileri kullanıcıdan istemeli: - VPS CPU
modeli/vCPU - RAM - Disk türü ve boş alan - İşletim sistemi - Docker
desteği - Domain ve DNS durumu - Mevcut çalışan servisler

Bu bilgiler olmadan kaynak tüketimi yüksek production mimarisi seçme.

------------------------------------------------------------------------

# 14. Test stratejisi

## Backend

-   Domain unit tests
-   Application service tests
-   Permission tests
-   Tenant isolation tests
-   Repository/integration tests
-   API contract tests
-   Migration testleri

## AI service

-   Parser tests
-   Schema validation tests
-   Embedding dimension tests
-   Retrieval filter tests
-   RAG citation tests
-   Prompt injection testleri
-   Model timeout/error tests
-   Evaluation dataset regression tests

## Frontend

-   Form validation tests
-   Authentication/authorization UI tests
-   Critical user journey tests
-   Responsive layout tests
-   API error/loading state tests

## Uçtan uca senaryolar

1.  Bireysel kullanıcı kayıt olur, CV yükler, parsing sonucunu onaylar.
2.  Kullanıcı ilan ekler ve CV--ilan eşleştirmesi alır.
3.  Kullanıcı ilanı başvuru listesine ekler ve aşama değiştirir.
4.  Kullanıcı kariyer asistanına soru sorar ve kaynakları görür.
5.  Şirket oluşturulur, ikinci kullanıcı davet edilir.
6.  İK CV yükleyerek aday oluşturur.
7.  İK doğal dil ile aday arar.
8.  Bir şirketin kullanıcısı başka şirketin adayına erişmeye çalışır ve
    erişim reddedilir.
9.  AI servisi kapalıyken backend kontrollü hata verir; sistemin geri
    kalanı çalışmaya devam eder.
10. LLM hatalı JSON döndürdüğünde veri bozulmaz ve iş kontrollü hata
    durumuna geçer.

------------------------------------------------------------------------

# 15. İlk sürüm için demo verileri

Demo verileri gerçek kişilere ait olmamalıdır. Sentetik CV ve ilanlar
kullanılmalıdır.

Önerilen demo profilleri: - Junior frontend developer - Mid-level .NET
backend developer - Senior Java backend developer - Data analyst -
DevOps engineer

Önerilen demo ilanları: - .NET Backend Developer - Full Stack
Developer - Data Analyst - DevOps Engineer - AI Engineer

Demo verileri: - Gerçek şirket veya gerçek kişi izlenimi vermeyecek
şekilde sentetik olmalı. - CV metinleri test amacıyla yeterli
çeşitliliğe sahip olmalı. - Matching testleri için beklenen doğrudan,
ilişkili, eksik ve bilinmeyen beceri örnekleri hazırlanmalı. - Demo
ortamı dışında otomatik seed edilmemeli.

------------------------------------------------------------------------

# 16. Tasarım ve ürün kalitesi beklentileri

-   Profesyonel SaaS görünümü.
-   Gereksiz animasyon ve görsel kalabalık yok.
-   Tutarlı spacing, typography, renk ve component sistemi.
-   Dashboard'lar gerçek iş akışına hizmet etmeli.
-   Tablo, filtre, arama, pagination ve empty state'ler düzgün
    çalışmalı.
-   Responsive davranış.
-   Formlarda anlaşılır validation mesajları.
-   AI çıktıları düzenlenebilir ve kaynakları görülebilir olmalı.
-   Loading state sırasında kullanıcının ne beklediği açıklanmalı.
-   Hatalar teknik stack trace olarak kullanıcıya gösterilmemeli.
-   Türkçe localization ilk günden düşünülmeli; İngilizceye
    genişletilebilir olmalı.

------------------------------------------------------------------------

# 17. Claude için görev yürütme şablonu

Her faza başlamadan önce Claude şu formatta yanıt vermeli:

1.  **Mevcut durum:** İlgili dosyalar ve mevcut mimari.
2.  **Hedef:** Bu görevin çözeceği problem.
3.  **Plan:** Değiştirilecek/oluşturulacak dosyalar ve adımlar.
4.  **Referans uyumu:** ABP referans projesinden hangi desenlerin
    kullanılacağı.
5.  **Riskler:** Migration, breaking change, security veya data
    riskleri.
6.  **Kabul kriterleri:** Görevin tamamlandığını nasıl anlayacağız?
7.  **Test planı:** Hangi test ve build komutları çalıştırılacak?

Uygulama sonrasında:

1.  Yapılan değişiklikleri listele.
2.  Çalıştırılan test/build komutlarını ve sonuçlarını yaz.
3.  Çalıştırılamayan testleri nedenleriyle belirt.
4.  Bilinen eksikleri ve riskleri belirt.
5.  `IMPLEMENTATION_PLAN.md` ilerleme durumunu güncelle.
6.  Bir sonraki küçük görevi öner.

Claude bir fazın tüm alt görevlerini tek yanıtta üretmeye çalışmamalı.
Kullanıcı token limitini verimli kullanmak için her seferinde tek bir
küçük ve doğrulanabilir görev üzerinde ilerlemelidir.

------------------------------------------------------------------------

# 18. Claude'e verilecek ilk prompt

Bu dosyayı repository köküne `PROJECT_SPEC.md` adıyla koyduktan ve ABP
referans projelerini Claude'in erişebileceği bir klasörde paylaştıktan
sonra aşağıdaki prompt ile başla:

> `PROJECT_SPEC.md` dosyasını baştan sona oku. Henüz uygulama kodu
> yazma.
>
> Önce repository'nin mevcut yapısını ve sana sağladığım ABP referans
> projelerini incele. Referans projelerin mimarisini, ABP modül
> organizasyonunu, katmanlarını, naming convention'larını, dependency
> injection, permission, entity/repository, AppService, DTO, EF Core
> mapping, migration, multi-tenancy, testing ve configuration
> yaklaşımlarını çıkar.
>
> Bu projede referans mimariyi birincil standart olarak kullanacağız.
> Referans projede bulunmayan veya ürün gereksinimleri nedeniyle
> farklılaşması gereken noktaları ayrıca belirt. Referans projelerin
> kodunu körü körüne kopyalama ve mevcut projede gereksiz
> framework/package upgrade yapma.
>
> Şu dosyaları oluştur: - `docs/REFERENCE_ARCHITECTURE.md` -
> `docs/IMPLEMENTATION_PLAN.md` - `docs/ARCHITECTURE.md` (ilk taslak) -
> `docs/OPEN_QUESTIONS.md`
>
> Önce yalnızca analiz ve planlama yap. Mevcut repository'de değişiklik
> yapman gerekiyorsa yalnızca bu dokümantasyon dosyalarını oluştur.
> Sonunda önerdiğin solution yapısını, teknoloji sürümlerini, modül
> sınırlarını, riskleri ve ilk geliştirme fazını açıkla. Kritik kararlar
> için benden onay iste.

------------------------------------------------------------------------

# 19. Başarı ölçütü

Bu proje yalnızca "LLM'e soru sorulan bir chatbot" olarak kalmamalıdır.
Portföyde aşağıdaki yetkinlikleri kanıtlamalıdır:

-   ABP/.NET ile gerçek bir multi-tenant SaaS backend'i
-   DDD ve modüler mimari
-   Güvenli dosya işleme ve doküman pipeline'ı
-   Local LLM inference
-   Embedding ve vector search
-   Kaynak gösteren RAG
-   Açıklanabilir semantic matching
-   Agentic workflow tasarımı
-   Structured output ve validation
-   AI evaluation ve regression test
-   Tenant isolation ve kişisel veri güvenliği
-   Docker ile self-hosted deployment
-   Gerçek kullanıcı akışlarına sahip fullstack ürün

**Öncelik sırası:** Önce güvenilir ve çalışan ürün akışları, sonra AI
özelliklerinin kapsamını genişletmek, en son fine-tuning ve gelişmiş
agent senaryoları. Her AI özelliği ölçülebilir, açıklanabilir ve
gerektiğinde devre dışı bırakılabilir olmalıdır.
