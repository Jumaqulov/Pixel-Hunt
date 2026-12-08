// Older comparison players start on the board. New players start on the main
// menu on every load. Use ordinary keyboard input, including in embedded tests.
module.exports=async function enterGame(page,frame=page){
 const canvas=frame.locator('canvas');
 if(await canvas.getAttribute('aria-keyshortcuts')){
  await canvas.focus();
  await page.keyboard.press('Enter');
  await page.waitForTimeout(160);
 }
};
