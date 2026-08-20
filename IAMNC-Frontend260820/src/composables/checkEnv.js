/**
 * 檢查當前環境
 * 根據 location.host 判斷是哪個環境
 *
 * @returns {string} 環境名稱: 'development' | 'dev' | 'sit' | 'uat' | 'prod'
 */
const checkEnv = () => {
  switch (location.host) {
    case 'localhost:5174': // Vite dev server
      return 'development';
    case 'med3appdev.intra.nhi.gov.tw':
      return 'dev';
    case 'med3appsit.intra.nhi.gov.tw':
      return 'sit';
    case 'med3appuat.intra.nhi.gov.tw':
      return 'uat';
    default:
      return 'prod';
  }
};

export default checkEnv;
