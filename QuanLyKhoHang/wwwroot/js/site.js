// ===== Form lập phiếu nhập / xuất: thêm - bớt dòng hàng, tự tính thành tiền =====
(function () {
    const bang = document.getElementById('bang-dong');
    if (!bang) return;
    const tbody = bang.querySelector('tbody');
    const laXuat = bang.dataset.loai === 'xuat';
    const dinhDang = n => (Math.round(n) || 0).toLocaleString('vi-VN');

    function danhSoLai() {
        tbody.querySelectorAll('tr').forEach((tr, i) => {
            tr.querySelector('.stt').textContent = i + 1;
            tr.querySelectorAll('[name]').forEach(el => el.name = el.name.replace(/Dong\[\d+\]/, `Dong[${i}]`));
        });
    }

    function tinhLai() {
        let tong = 0;
        tbody.querySelectorAll('tr').forEach(tr => {
            const chon = tr.querySelector('select');
            const sl = parseFloat(tr.querySelector('.o-sl').value) || 0;
            const gia = parseFloat(tr.querySelector('.o-gia').value) || 0;
            const tt = sl * gia;
            tong += tt;
            tr.querySelector('.thanh-tien').textContent = dinhDang(tt);
            const opt = chon.selectedOptions[0];
            const oTon = tr.querySelector('.ton');
            if (oTon) {
                const ton = opt && opt.dataset.ton ? parseInt(opt.dataset.ton) : null;
                oTon.textContent = ton === null ? '' : 'Tồn: ' + ton + (opt.dataset.dvt ? ' ' + opt.dataset.dvt : '');
                oTon.classList.toggle('text-danger', laXuat && ton !== null && sl > ton);
                oTon.classList.toggle('fw-bold', laXuat && ton !== null && sl > ton);
            }
        });
        document.getElementById('tong-tien').textContent = dinhDang(tong) + ' đ';
    }

    tbody.addEventListener('change', e => {
        if (e.target.tagName === 'SELECT') {
            const opt = e.target.selectedOptions[0];
            const oGia = e.target.closest('tr').querySelector('.o-gia');
            if (opt && opt.dataset.gia && (!oGia.value || oGia.value === '0')) oGia.value = opt.dataset.gia;
        }
        tinhLai();
    });
    tbody.addEventListener('input', tinhLai);
    tbody.addEventListener('click', e => {
        const nut = e.target.closest('.xoa-dong');
        if (!nut) return;
        if (tbody.querySelectorAll('tr').length > 1) nut.closest('tr').remove();
        danhSoLai(); tinhLai();
    });
    document.getElementById('them-dong').addEventListener('click', () => {
        const mau = tbody.querySelector('tr').cloneNode(true);
        mau.querySelector('select').value = '';
        mau.querySelector('.o-sl').value = 1;
        mau.querySelector('.o-gia').value = '';
        mau.querySelectorAll('.field-validation-error').forEach(x => x.textContent = '');
        tbody.appendChild(mau);
        danhSoLai(); tinhLai();
    });
    tinhLai();
})();
