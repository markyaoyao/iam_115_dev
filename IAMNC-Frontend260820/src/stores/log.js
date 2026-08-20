import { ref } from 'vue';
import { defineStore } from 'pinia';
import { clientIp, frontendLog } from '@/api/modules/request.js';

export const useLogStore = defineStore('log', () => {
  // browser 數據
  const browserName = ref('Unknown');
  const browser = () => {
    const { userAgent } = navigator;
    if (userAgent.includes('Chrome') && !userAgent.includes('Edge')) {
      browserName.value = 'Chrome';
    } else if (userAgent.includes('Firefox')) {
      browserName.value = 'Firefox';
    } else if (userAgent.includes('Safari') && !userAgent.includes('Chrome')) {
      browserName.value = 'Safari';
    } else if (userAgent.includes('Edge')) {
      browserName.value = 'Edge';
    } else if (userAgent.includes('MSIE') || userAgent.includes('Trident')) {
      browserName.value = 'InternetExplorer';
    }
    sessionStorage.setItem('Browser', browserName.value);
  };

  // OS數據
  const os = ref('');
  const getOS = () => {
    const uA = navigator.userAgent;
    if (/Windows NT/i.test(uA)) {os.value = 'Windows';} else if (/Mac OS X/i.test(uA)) {os.value = 'macOS';} else if (/Android/i.test(uA)) {os.value = 'Android';} else if (/iPhone|iPad|iPod/i.test(uA)) {os.value = 'iOS';} else if (/Linux/i.test(uA)) {os.value = 'Linux';}
    sessionStorage.setItem('OS', os.value);
  };
  const clientIpValue =ref('');
  const clientIpGet = async () => {
    const ip = await clientIp(); 
    if(ip.status===200){
      clientIpValue.value =ip.data.ip;
    }else{
      clientIpValue.value ='首頁ip';
    }
  };

  // log
  const systemLog = async (startTime, endTime, staryTime, from) => { 
    try {
      const useInfo = JSON.parse(localStorage.getItem('user'));
      if (useInfo) {
        clientIpGet();
        const query = {
          logTime: endTime.toString(),
          namespace: null,
          machinename: os.value,
          processname: useInfo.user,
          busCode: null,
          requestPath: from.href,
          logger: staryTime.toString(),
          clientIP: clientIpValue.value.toString(),
          userId: useInfo.userId,
          userName: useInfo.user,
          userRole: useInfo.user,
          userOs: os.value,
          userBrowser: browserName.value,
          branchCode: useInfo.group.toString(),
          sessionId: useInfo.userId,
          pageId: from.href,
          duration: staryTime.toString(),
          level: from.name,
          message: `頁面:${from.name} Log紀錄成功!`
        };
        const res = await frontendLog(query);
        if(res.status===200){
          console.log(`頁面:${from.name} Log紀錄成功!`);
        }
      }
    } catch (error) {
      console.log(error);
    }
  };
  return {
    browserName,
    browser,
    getOS,
    os,
    clientIpGet,
    systemLog
  };
});
