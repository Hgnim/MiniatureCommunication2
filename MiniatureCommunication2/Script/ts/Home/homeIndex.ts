export function init() {
    (window as any).homeTest_click = homeTest_click;
}

function homeTest_click() {
    alert(`test ${urlPathBase}`);
}