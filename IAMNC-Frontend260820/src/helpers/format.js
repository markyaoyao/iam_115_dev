// 如果小於10補零
export const setZero = value => {
  if (value < 10) {value = `0${value}`;}
  return value;
};

export const dateFilter = (array, lists) => {
  array.map(item => {
    const query = {
      id: item.userId,
      idItem: item.userId,
      subject: `${item.userId}-${item.userName}`
    };
    lists.push(query);
    return lists;
  });
};

export const filterDropDrop  = (arr, it, id) => {
  arr.forEach(item => {
    if(item.id.indexOf(id)!==-1){  
      if(item.id===id){
        return  it.title=item.subject;
      }
    }
  });   
};

// 共用過濾貨幣
export const  formatCurreney =number => {
  return number.toString().replace(/\B(?=(\d{3})+(?!\d))/g, ',');
};
