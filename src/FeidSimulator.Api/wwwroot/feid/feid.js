const buttonHost = document.querySelector('#google-button');
const status = document.querySelector('#status');
const error = document.querySelector('#error');
const account = document.querySelector('#account');
const accountFields = document.querySelector('#account-fields');

function showError(message) {
  error.textContent = message;
  error.classList.remove('hidden');
  status.classList.add('hidden');
}

function field(label, value) {
  const item = document.createElement('div');
  item.className = 'field-value';
  const caption = document.createElement('span');
  caption.textContent = label;
  const content = document.createElement('strong');
  content.textContent = value || '—';
  item.append(caption, content);
  return item;
}

async function authenticate(credential, returnUrl) {
  error.classList.add('hidden');
  account.classList.add('hidden');
  status.textContent = 'Đang xác thực với FEID Simulator…';
  status.classList.remove('hidden');
  const response = await fetch('/api/feid/auth/google', {
    method: 'POST',
    headers: { Authorization: `Bearer ${credential}` }
  });
  const payload = await response.json().catch(() => ({}));
  if (!response.ok) throw new Error(payload.detail || payload.title || 'Không thể xác thực tài khoản FEID.');

  if (returnUrl) {
    const target = new URL(returnUrl);
    target.hash = `credential=${encodeURIComponent(credential)}`;
    window.location.replace(target.href);
    return;
  }

  accountFields.replaceChildren(
    field('FEID ID', payload.feidId),
    field('Họ tên', payload.fullName),
    field('Google email', payload.email),
    field('Loại tài khoản', payload.accountType),
    field('Mã trường', payload.institutionId),
    field('Trạng thái', payload.status)
  );
  status.classList.add('hidden');
  account.classList.remove('hidden');
}

function loadGoogle(clientId, returnUrl) {
  return new Promise((resolve, reject) => {
    const script = document.createElement('script');
    script.src = 'https://accounts.google.com/gsi/client';
    script.async = true;
    script.onload = () => {
      try {
        google.accounts.id.initialize({
          client_id: clientId,
          auto_select: false,
          callback: response => response.credential
            ? authenticate(response.credential, returnUrl).catch(reason => showError(reason.message))
            : showError('Google không trả về thông tin đăng nhập.')
        });
        google.accounts.id.renderButton(buttonHost, {
          type: 'standard', theme: 'outline', size: 'large', text: 'signin_with', locale: 'vi', width: 320
        });
        resolve();
      } catch (reason) { reject(reason); }
    };
    script.onerror = () => reject(new Error('Không tải được Google Identity Services.'));
    document.head.append(script);
  });
}

try {
  const response = await fetch('/feid/config', { cache: 'no-store' });
  const config = await response.json();
  if (!config.googleClientId) throw new Error('Chưa cấu hình Feid:GoogleClientId.');
  await loadGoogle(config.googleClientId, config.rlamsReturnUrl);
  status.textContent = 'Chọn tài khoản Google đã được khai báo trong database FEID.';
} catch (reason) {
  showError(reason.message || 'Đăng nhập Google chưa khả dụng.');
}
