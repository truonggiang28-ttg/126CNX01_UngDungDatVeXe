/* Tương tác giao diện. Máy chủ kiểm tra ghế và điểm dừng khi đặt vé. */
(() => {
    document.documentElement.classList.add('js');
    const nutMenu = document.getElementById('nut-menu');
    const menu = document.getElementById('menu-chinh');

    function datTrangThaiMenu(dangMo) {
        menu.classList.toggle('dang-mo', dangMo);
        nutMenu.setAttribute('aria-expanded', String(dangMo));
        nutMenu.setAttribute('aria-label', dangMo ? 'Đóng điều hướng' : 'Mở điều hướng');
    }

    nutMenu.addEventListener('click', () => datTrangThaiMenu(!menu.classList.contains('dang-mo')));
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && menu.classList.contains('dang-mo')) {
            datTrangThaiMenu(false);
            if (nutMenu.getClientRects().length) nutMenu.focus();
        }
    });

    function chuanHoa(tuKhoa) {
        return tuKhoa.toLocaleLowerCase('vi-VN').normalize('NFD')
            .replace(/[\u0300-\u036f]/g, '').replace(/đ/g, 'd').trim().replace(/\s+/g, ' ');
    }

    document.querySelectorAll('[data-loc-diem]').forEach(oNhap => {
        const danhSach = document.getElementById(oNhap.dataset.locDiem);
        const thongBao = document.getElementById(oNhap.dataset.thongBao);
        const canhBao = document.getElementById(oNhap.dataset.canhBao);
        const khongCoKetQua = danhSach.querySelector('.khong-co-diem');
        const nutTiep = oNhap.form.querySelector('[data-tiep-diem]');
        const diemDaChon = document.querySelector(`[data-diem-da-chon="${danhSach.id}"]`);
        const cacDiem = [...danhSach.querySelectorAll('.lua-chon-tram')].map(hang => {
            const ten = hang.querySelector('strong').textContent;
            const diaChi = hang.querySelector('small').textContent;
            return { hang, ten, radio: hang.querySelector('input[type="radio"]'), tuKhoa: chuanHoa(`${ten} ${diaChi}`) };
        });

        function capNhatDiemDaChon() {
            const diem = cacDiem.find(muc => muc.radio.checked);
            canhBao.hidden = !diem || !diem.hang.hidden;
            nutTiep.disabled = !diem || diem.hang.hidden;
            diemDaChon.textContent = diem?.ten ?? 'Chưa chọn';
        }

        function locDiem() {
            const tuKhoa = chuanHoa(oNhap.value);
            let soKetQua = 0;
            for (const diem of cacDiem) {
                diem.hang.hidden = !diem.tuKhoa.includes(tuKhoa);
                if (!diem.hang.hidden) soKetQua++;
            }
            khongCoKetQua.hidden = soKetQua > 0;
            thongBao.textContent = tuKhoa ? `${soKetQua} / ${cacDiem.length} điểm phù hợp` : `${cacDiem.length} điểm ${oNhap.dataset.nhanDiem}`;
            capNhatDiemDaChon();
        }

        danhSach.addEventListener('change', capNhatDiemDaChon);
        oNhap.addEventListener('input', locDiem);
        locDiem();
    });
})();
