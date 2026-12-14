import os
from pathlib import Path
from playwright.sync_api import sync_playwright, expect

def check_layout(page):
    assert page.evaluate('document.documentElement.scrollWidth <= innerWidth + 1'), 'Horizontal overflow'

def run(page, base):
    page.add_init_script('Math.random = () => 0')
    page.goto(base+'/',wait_until='networkidle')
    cells=page.locator('.cell')
    cells.nth(0).click();page.wait_for_timeout(600)
    cells.nth(3).click();page.wait_for_timeout(600)
    cells.nth(6).click()
    expect(page.locator('#status')).to_contain_text('This round is yours')
    expect(page.locator('#you')).to_have_text('1')
    expect(page.locator('.winner')).to_have_count(3)
    page.get_by_role('button',name='Start a new round').click()
    cells.nth(0).click()
    page.get_by_role('button',name='Start a new round').click()
    page.wait_for_timeout(700)
    assert all(text=='' for text in cells.all_text_contents()), 'Old CPU timer affected the reset board'
    for width in [360,390,768,1440]:
        page.set_viewport_size({'width':width,'height':900});check_layout(page)


def main():
    with sync_playwright() as p:
        browser = p.chromium.launch(executable_path=os.environ.get('CHROMIUM_PATH', '/usr/bin/chromium'), headless=True, args=['--no-sandbox'])
        page = browser.new_page(viewport={'width':1440,'height':1000})
        errors=[]
        page.on('pageerror', lambda error: errors.append(str(error)))
        run(page, os.environ.get('BASE_URL', 'http://127.0.0.1:8771'))
        assert not errors, errors
        browser.close()

if __name__ == '__main__':
    main()
