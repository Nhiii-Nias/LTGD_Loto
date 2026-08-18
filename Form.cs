/*====================================
 * Nguyễn Yến Nhi - 2354050086
 * Phú Thanh Thiện - 2354050124
 =====================================*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; 

namespace LTGD_BTL_Loto
{
    public partial class Form : System.Windows.Forms.Form
    {
        Random rd = new Random();

        //Tạo mảng lưu các số của tờ loto
        int[,] to1 = new int[9, 9];
        int[,] to2 = new int[9, 9];

        //Lưu trữ thông tin chơi;
        int soLanChoi = 0;
        int soTien = 100;
        int tienCuoc = 50;

        //Danh sách lưu trữ các số có thể gọi
        private List<int> soCoTheGoi = Enumerable.Range(1, 90).ToList();
        //Danh sách các số đã gọi
        private List<int> soDaGoi = new List<int>();

        //Kiểm tra game đã bắt đầu chưa
        private bool isGameStart = false;
        //Kiểm tra người chơi có đang để auto chọn không
        private bool isAutoChon = false;
        //Kiểm tra game có đang tự động gọi số không
        private bool isAutoGoi = false;

        //Timer dùng để gọi số tự động
        private Timer autoCallTimer = new Timer();
        
        public Form()
        {
            InitializeComponent();
        }

        //Tạo sự kiện "Hộp thoại xác nhận" trước khi đóng form
        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            //Tạo hộp thoại xác nhận có muốn thoát game hay không
            DialogResult kq = MessageBox.Show(
                "Bạn muốn nghỉ game sao :<< ?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            //Chọn "No" thì hủy form xác nhận kết thúc, chương trình vẫn tiếp tục
            if (kq == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        //Các sự kiện khi form bắt đầu
        private void Form_Load(object sender, EventArgs e)
        {
            Init();
            Tao2ToLoto();
        }

        //Thông số khởi tạo game (Bản gốc)
        private void Init()
        {
            //Đặt màu nền của các tờ loto thành màu trắng
            PnLoto1.BackColor = Color.White;
            PnLoto1.BackColor = Color.White;

            //Ẩn tất cả các button ở các tờ loto (TableLayoutPanel1,2)
            foreach (Control control in PnLoto1.Controls)
            {
                if (control is Button bt)
                {
                    bt.Visible = false;
                    bt.BackColor = Color.White; //Reset lại màu nền cho nút (nếu có màu highlight từ ván trước)
                    bt.ForeColor = SystemColors.ControlText; //Reset màu chữ
                }
            }
            foreach (Control control in PnLoto2.Controls)
            {
                if (control is Button bt)
                {
                    bt.Visible = false;
                    bt.BackColor = Color.White; //Reset lại màu nền cho nút (nếu có màu highlight từ ván trước)
                    bt.ForeColor = SystemColors.ControlText; //Reset màu chữ
                }
            }

            //Reset danh sách số đã gọi và danh sách số được gọi
            soCoTheGoi = Enumerable.Range(1, 90).ToList();
            soDaGoi.Clear();
            lbSo.Text = "";
            lbLichSu.Items.Clear();
            isGameStart = false;
        }

        //Hiển thị các button lên panel
        private void HienThi(int[,] to, TableLayoutPanel panel)
        {
            //Màu ngẫu nhiên cho các tờ loto
            Color randomColor = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));
            panel.BackColor = randomColor;

            //Hiển thị các số lên button
            for (int hang = 0; hang < 9; hang++)
            {
                for (int cot = 0; cot < 9; cot++)
                {
                    Button bt = panel.GetControlFromPosition(cot, hang) as Button;
                    if (bt != null)
                    {
                        int so = to[hang, cot];
                        if (so > 0)
                        {
                            bt.Text = so.ToString();
                            bt.Visible = true;
                            bt.BackColor = Color.White; //Reset màu nền
                            bt.ForeColor = SystemColors.ControlText; //Reset màu chữ
                            bt.Click += button_Click;
                        }
                        else
                        {
                            bt.Visible = false;
                            bt.Text = ""; //Xóa text cũ của nút ẩn cho sạch
                            bt.Click -= button_Click;
                        }
                    }
                }
            }
        }

        //Tạo tờ loto
        private int[,] TaoToLoto(List<int> danhSachSo)
        {
            //Lưu các số, môi ô tương ứng 1 button
            int[,] toLoto = new int[9, 9];
            //Đếm sl ô đã gán số (Mỗi hàng và cột chỉ được max 5 số)
            int[] demHang = new int[9];
            int[] demCot = new int[9];

            //Gom theo cột (VD: Cột 0: 1->9; Cột 1: 10->19; Cột 2: 20->29;...)
            Dictionary<int, List<int>> soTheoCot = new Dictionary<int, List<int>>();
            for (int i = 0; i < 9; i++) soTheoCot[i] = new List<int>();

            //Xác định các số được thêm vào phải tương ứng với cột
            foreach (int so in danhSachSo)
            {
                //Xác định số đó nằm ở cột nào
                //Vì 90 là số đặc biệt nên sẽ được đưa vào cột 8 (Chứ không phải cột 9 - không có cột này)
                int cot = (so == 90) ? 8 : (so / 10);
                soTheoCot[cot].Add(so);
            }

            //Sắp xếp số trong từng cột (quan trọng)
            for (int i = 0; i < 9; i++) soTheoCot[i].Sort();


            int soDaDat = 0;
            //Xử lý từng cột theo thứ tự ngẫu nhiên
            List<int> columnsOrder = Enumerable.Range(0, 9).OrderBy(x => rd.Next()).ToList();
            foreach (int cot in columnsOrder)
            {
                //Nếu cột này không có số nào (do dùng danh sách cân bằng thì luôn có)
                if (!soTheoCot.ContainsKey(cot) || soTheoCot[cot].Count == 0) continue;

                List<int> soCanDatChoCotNay = soTheoCot[cot];
                int soLuongCanDat = soCanDatChoCotNay.Count; //Sẽ luôn là 5 với danh sách cân bằng

                //Tìm tất cả các hàng còn trống chỗ (< 5 số) cho cột này
                List<int> hangHopLe = new List<int>();
                for (int h = 0; h < 9; h++)
                {
                    //Chỉ hợp lệ nếu hàng đó chưa có số và hàng đó còn chỗ
                    if (toLoto[h, cot] == 0 && demHang[h] < 5)
                    {
                        hangHopLe.Add(h);
                    }
                }

                //Xáo trộn danh sách các hàng hợp lệ này
                hangHopLe = hangHopLe.OrderBy(x => rd.Next()).ToList();

                //Kiểm tra xem có đủ hàng hợp lệ không? (Với danh sách cân bằng và logic này, thường sẽ đủ)
                if (hangHopLe.Count < soLuongCanDat)
                {
                    Console.WriteLine($"DEBUG: Thiếu hàng hợp lệ cho cột {cot}. Cần {soLuongCanDat}, chỉ còn {hangHopLe.Count} hàng phù hợp.");
                    return null; // Thất bại nếu không đủ hàng
                }

                //Lấy đúng số lượng hàng cần thiết (5 hàng) từ danh sách đã xáo trộn và đặt các số tương ứng vào đó
                for (int i = 0; i < soLuongCanDat; i++) //soLuongCanDat sẽ là 5
                {
                    int hangDuocChon = hangHopLe[i];
                    int soDeDat = soCanDatChoCotNay[i];

                    // Đặt số và cập nhật bộ đếm
                    toLoto[hangDuocChon, cot] = soDeDat;
                    demHang[hangDuocChon]++;
                    demCot[cot]++; // Cột này sẽ tăng đến 5
                    soDaDat++;
                }
            }//Kết thúc xử lý 1 cột

            //Kiểm tra cuối cùng (Để đảm bảo 5x5)
            if (soDaDat != 45)
            {
                Console.WriteLine($"DEBUG (Sau khi đặt): Tổng số đã đặt là {soDaDat} != 45");
                return null;
            }
            for (int i = 0; i < 9; i++)
            {
                //Do dùng danh sách cân bằng, demCot[i] phải là 5
                //Do đặt 45 số vào 9 hàng, demHang[i] cũng phải là 5
                if (demHang[i] != 5 || demCot[i] != 5)
                {
                    Console.WriteLine($"DEBUG (Sau khi đặt): Sai số lượng hàng/cột {i}. Hàng: {demHang[i]}, Cột: {demCot[i]}");
                    return null;
                }
            }
            return toLoto;
        }

        private List<int> TaoDanhSachSoCanBangCot()
        {
            List<int> danhSachKetQua = new List<int>();
            //Từ điển lưu trữ TẤT CẢ các số (1-90) theo cột của chúng
            Dictionary<int, List<int>> tatCaSoTheoCot = new Dictionary<int, List<int>>();

            //Phân loại tất cả 90 số vào các cột
            for (int i = 0; i < 9; i++) tatCaSoTheoCot[i] = new List<int>();
            for (int so = 1; so <= 90; so++)
            {
                int cot = (so == 90) ? 8 : (so / 10); // Xác định cột
                tatCaSoTheoCot[cot].Add(so);
            }

            //Với mỗi cột (0 đến 8)
            for (int cot = 0; cot < 9; cot++)
            {
                //Lấy danh sách các số thuộc cột này
                List<int> soTrongCot = tatCaSoTheoCot[cot];
                //Xáo trộn danh sách đó lên
                soTrongCot = soTrongCot.OrderBy(x => rd.Next()).ToList();
                //Chọn ra đúng 5 số đầu tiên sau khi xáo trộn
                danhSachKetQua.AddRange(soTrongCot.Take(5));
            }

            //danhSachKetQua bây giờ chứa đúng 45 số, và đảm bảo có 5 số từ mỗi dải cột.
            //Xáo trộn lần cuối cùng nếu cần (thường không ảnh hưởng đến bước sau)
            return danhSachKetQua.OrderBy(x => rd.Next()).ToList();
        }

        private void Tao2ToLoto()
        {
            const int maxRetries = 1000;
            int attempts = 0;
            to1 = null;
            to2 = null;

            do
            {
                attempts++;

                //Tạo 2 danh sách đã cân bằng
                List<int> danhSachCanBang1 = TaoDanhSachSoCanBangCot();
                List<int> danhSachCanBang2 = TaoDanhSachSoCanBangCot(); //Tạo riêng cho tờ 2

                //Có thể thêm kiểm tra để đảm bảo 2 danh sách khác nhau (hiếm khi trùng)

                //Gọi TaoToLoto với danh sách đã cân bằng
                to1 = TaoToLoto(danhSachCanBang1);

                if (to1 != null)
                {
                    to2 = TaoToLoto(danhSachCanBang2);
                }
                else
                {
                    to2 = null;
                }

                // Nếu tạo thành công cả hai thì thoát
                if (to1 != null && to2 != null)
                {
                    Console.WriteLine($"DEBUG: Tạo phiếu OK (dùng bộ cân bằng) sau {attempts} lần thử.");
                    break; // Thoát do-while
                }
                Console.WriteLine($"DEBUG: Tạo phiếu (dùng bộ cân bằng) thất bại lần {attempts}. Thử lại...");


            } while (attempts < maxRetries);

            // ---- KIỂM TRA KẾT QUẢ CUỐI CÙNG (như cũ) ----
            if (to1 == null || to2 == null)
            {
                MessageBox.Show("Lỗi: Không tạo được phiếu hợp lệ sau nhiều lần thử. Thử lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btGoiSo.Enabled = false;
                btTuDongGoi.Enabled = false;
                return;
            }

            // ---- Hiển thị nếu thành công (như cũ) ----
            HienThi(to1, PnLoto1);
            HienThi(to2, PnLoto2);
            btGoiSo.Enabled = true;
            btTuDongGoi.Enabled = true;
            btDoiTo.Enabled = true;
        }

        //Hàm gọi số tiếp theo
        private void GoiSo()
        {
            if (soCoTheGoi.Count == 0)
            {
                lbSo.Text = "Hết";
                MessageBox.Show("Đã gọi hết số!", "Thông báo");
                DungAutoGoi();
                return;
            }

            int index = rd.Next(soCoTheGoi.Count);
            int calledNum = soCoTheGoi[index];
            soCoTheGoi.RemoveAt(index);
            soDaGoi.Add(calledNum);

            lbSo.Text = calledNum.ToString();
            lbLichSu.Items.Insert(0, calledNum.ToString());

            if (isAutoChon)
            {
                Highlight(calledNum);
            }
            else
            {
                if (rbToTrai.Checked)
                {
                    Highlight(PnLoto2, calledNum);
                }
                else if (rbToPhai.Checked)
                {
                    Highlight(PnLoto1, calledNum);
                }
            }
            Thang();
        }

        //Hàm gọi số tự động (Cho đến khi hết số)
        private void timer1_Tick(object sender, EventArgs e)
        {
            GoiSo();
            if (soCoTheGoi.Count == 0) DungAutoGoi();
        }

        private void AutoGoi()
        {
            isAutoGoi = true;
            autoCallTimer.Interval = 1500;
            autoCallTimer.Tick += timer1_Tick;
            autoCallTimer.Start();
            btTuDongGoi.Text = "Dừng auto gọi";
        }

        //Hàm dừng gọi số tự động
        private void DungAutoGoi()
        {
            isAutoGoi = false;
            autoCallTimer.Stop();
            autoCallTimer.Tick -= timer1_Tick;
            btTuDongGoi.Text = "Auto gọi";
        }


        //Hàm highlight số được chọn
        private void Highlight(TableLayoutPanel panel, int number)
        {
            foreach (Control c in panel.Controls)
            {
                if (c is Button bt && bt.Text == number.ToString())
                {
                    bt.BackColor = Color.LightGreen;
                    bt.ForeColor = Color.Red;
                    break;
                }
            }
        }
        private void Highlight(int number)
        {
            Highlight(PnLoto1, number);
            Highlight(PnLoto2, number);
        }

        //Hàm kiểm tra điều kiện bắt đầu
        private void isStart(bool st)
        {
            if (isGameStart == true)
            {
                btDoiTo.Enabled = false;
                rbToPhai.Enabled = false;
                rbToTrai.Enabled = false;
                btBatDau.Enabled = false;
            }
            else
            {
                btDoiTo.Enabled = true;
                rbToPhai.Enabled = true;
                rbToTrai.Enabled = true;
                btBatDau.Enabled = true;
            }
        }

        //Hàm kiểm tra tờ loto nào thắng
        private bool isLotoThang(TableLayoutPanel panel)
        {
            //Kiểm tra hàng
            for (int hang = 0; hang < 9; hang++)
            {
                int count = 0;
                for (int cot = 0; cot < 9; cot++)
                {
                    var ctrl = panel.GetControlFromPosition(cot, hang);
                    if (ctrl is Button bt && bt.Visible && bt.BackColor == Color.LightGreen) count++;

                }
                if (count == 5)
                {
                    for (int cot = 0; cot < 9; cot++)
                    {
                        var ctrl = panel.GetControlFromPosition(cot, hang);
                        if (ctrl is Button bt && bt.Visible && bt.BackColor == Color.LightGreen)
                        {
                            bt.BackColor = Color.Yellow;

                        }

                    }
                    return true;
                }
                   
            }
            //Kiểm tra cột
            for (int cot = 0; cot < 9; cot++)
            {
                int count = 0;
                for (int hang = 0; hang < 9; hang++)
                {
                    var ctrl = panel.GetControlFromPosition(cot, hang);
                    if (ctrl is Button bt && bt.Visible && bt.BackColor == Color.LightGreen) count++;
                }
                if (count == 5)
                {
                    for (int hang = 0; hang < 9; hang++)
                    {
                        var ctrl = panel.GetControlFromPosition(cot, hang);
                        if (ctrl is Button bt && bt.Visible && bt.BackColor == Color.LightGreen)
                        {
                            bt.BackColor = Color.Yellow;

                        }
                    }
                    return true;
                }
                
            }

            return false;
        }

        //Hàm kết quả thắng
        private void Thang()
        {
            bool to1Thang = isLotoThang(PnLoto1);
            bool to2Thang = isLotoThang(PnLoto2);

            if (to1Thang || to2Thang)
            {
                string message = "";
                bool playerChonTrai = rbToTrai.Checked;
                

                //Nếu người chơi chọn bên trái (Tờ 1)
                if(playerChonTrai)
                {
                    if (to1Thang)
                    {
                        message = "Bạn đã thắng rồiii :333";
                        soTien += tienCuoc;
                    }
                    else if (to2Thang)
                    {
                        message = "Thua mất tiêu rồi :<<<";
                        soTien -= tienCuoc;
                    }
                }
                //Nếu người chơi chọn bên phải
                else
                {
                    if (to1Thang)
                    {
                        message = "Thua mất tiêu rồi :<<<";
                        soTien-=tienCuoc;
                    }
                    else if (to2Thang)
                    {
                        message = "Bạn đã thắng rồiii :333";
                        soTien += tienCuoc;
                    }
                }
                //Cập nhật số lần chơi của người chơi thêm 1
                soLanChoi++;

                //Cập nhật thông tin lần chơi và số tiền
                lbSoLanChoi.Text = $"Số lần chơi: {soLanChoi}";
                lbTongTien.Text = $"{soTien}";

                //Khi đã có người thắng thì không tiếp tục gọi số nữa (Nếu đang random)
                DungAutoGoi();

                var result = MessageBox.Show($"{message}\nBạn muốn chơi lại không?", "Đã có người thắng!", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    Init();
                    Tao2ToLoto();
                }
                else
                {
                    Init();
                    Tao2ToLoto();
                    this.Close();
                }
                isGameStart = false;
                isStart(isGameStart);
            }
        }
        private void txtTienCuoc_TextChanged(object sender, EventArgs e)
        {
            if (isGameStart == false)
            {
                try
                {
                    int kt = int.Parse(txtTienCuoc.Text);

                    if(kt == 0)
                    {
                        //Tạo hộp thoại cảnh cáo lần cuối
                        DialogResult canhCao = MessageBox.Show(
                        "Không cho chơi free nha!! Điền số tiền vô y (~0~)",
                        "Cảnh cáo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                        //Trả về số tiền hiện có
                        tienCuoc = soTien;
                        txtTienCuoc.Text = lbTongTien.Text;
                    }
                    else if (kt <= soTien)
                    {
                        tienCuoc = kt;
                    }
                    else
                    {
                        if (soTien == 0)
                        {
                            //Tạo hộp thoại thông báo hết tiền
                            DialogResult kq = MessageBox.Show(
                                "Bạn đã nghèo và mất tất cả! Hãy reset cuộc đời làm lại~~",
                                "Bạn đã hết tiền",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                                Init();
                                //Reset các thông tin số về ban đầu
                                lbSoLanChoi.Text = $"Số lần chơi: {0}";
                                soLanChoi = 0;
                                soTien = 100;
                                lbTongTien.Text = "100";
                                tienCuoc = 50;
                                txtTienCuoc.Text = "50";
                                Tao2ToLoto();
                            
                        }
                        else
                        {
                            //Tạo hộp thoại thông báo không đủ tiền
                            DialogResult kq = MessageBox.Show(
                                "Có tiền đâu mà cược dữ vậy!! Giảm tiền xuống đi!",
                                "Không đủ tiền",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Error);

                            if (kq == DialogResult.No)
                            {
                                //Tạo hộp thoại cảnh cáo lần cuối
                                DialogResult canhCao = MessageBox.Show(
                                "Không giảm là mất tất cả đó nha (~0~) Có giảm hong??",
                                "Cảnh cáo",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                                if (kq == DialogResult.No)
                                {
                                    Init();
                                    //Reset các thông tin số về ban đầu
                                    lbSoLanChoi.Text = $"Số lần chơi: {0}";
                                    soLanChoi = 0;
                                    soTien = 100;
                                    lbTongTien.Text = "100";
                                    tienCuoc = 50;
                                    txtTienCuoc.Text = "50";
                                    Tao2ToLoto();
                                }
                                else
                                {
                                    tienCuoc = soTien;
                                    txtTienCuoc.Text = lbTongTien.Text;
                                }
                            }
                            else
                            {
                                tienCuoc = soTien;
                                txtTienCuoc.Text = lbTongTien.Text;
                            }
                        }
                    }
                }
                catch (System.FormatException)
                {
                    //Tạo hộp thoại cảnh cáo
                    DialogResult canhCao = MessageBox.Show(
                    "Không cho chơi free nha!! Điền số tiền vô y (~0~)",
                    "Cảnh cáo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        //=============================================================================
        //Nút đổi tờ: Đổi những tờ loto mới
        private void btDoiTo_Click(object sender, EventArgs e)
        {
            if (isGameStart == false)
            {
                Tao2ToLoto();
            }
        }

        //Nút reset: Khởi động lại game từ đầu (Đặt số tiền, lần chơi về mặc định)
        private void btReset_Click(object sender, EventArgs e)
        {
            Init();

            //Reset các thông tin số về ban đầu
            lbSoLanChoi.Text = $"Số lần chơi: {0}";
            soLanChoi = 0;
            soTien = 100;
            lbTongTien.Text = "100";
            tienCuoc = 50;
            txtTienCuoc.Text = "50";
            isGameStart = false;
            isStart(isGameStart);

            Tao2ToLoto();
        }

        //Nút bắt đầu: Khi bắt đầu game thì không cho đổi tờ nữa
        private void btBatDau_Click(object sender, EventArgs e)
        {
            isGameStart = true;
            isStart(isGameStart);
        }

        //Nút thoát: Kết thúc chương trình
        private void btThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        //Nút gọi số: Gọi số tiếp theo (Thủ công)
        private void btGoiSo_Click(object sender, EventArgs e)
        {
            if (isGameStart == true)
            {
                GoiSo();
                DungAutoGoi();
            }
        }

        //Nút tự động gọi: Random số tiếp theo theo thời gian
        private void btTuDongGoi_Click(object sender, EventArgs e)
        {
            if (isGameStart == true)
            {
                if (isAutoGoi == false)
                {
                    AutoGoi();
                }
                else
                {
                    DungAutoGoi();
                }
            }
        }

        //Nút auto chọn: Click để máy tự động highlight số đã gọi
        private void btAutoChon_Click(object sender, EventArgs e)
        {
            if (isGameStart == true)
            {
                if (isAutoChon == false)
                {
                    isAutoChon = true;
                    btAutoChon.Text = "Dừng auto chọn";
                    GoiSo();
                }
                else
                {
                    isAutoChon = false;
                    btAutoChon.Text = "Auto chọn";
                }
            }
        }

        //Nút click button: Chọn những button có số đã được gọi
        private void button_Click(object sender, EventArgs e)
        {
            Button bt = sender as Button;
            if (bt == null || string.IsNullOrEmpty(bt.Text)) return;

            int soTrenButton;
            if (!int.TryParse(bt.Text, out soTrenButton)) return;

            //Xác định panel chứa button đó
            TableLayoutPanel panelChuaButton = bt.Parent as TableLayoutPanel;

            //Kiểm tra xem có được phép click không (theo radio đang được chọn)
            bool duocPhepClick =
                (panelChuaButton == PnLoto1 && rbToTrai.Checked) ||
                (panelChuaButton == PnLoto2 && rbToPhai.Checked);

            // Kiểm tra số đã được gọi chưa
            if (soDaGoi.Contains(soTrenButton))
            {
                // Gọi hàm Highlight có sẵn để tô màu
                Highlight(panelChuaButton, soTrenButton);
            }
        }
    }
}
