-- Fictional development data. Fixed UUIDs make this safe to run repeatedly.

INSERT INTO addresses (id, line_1, line_2, town, county, postcode)
VALUES
    ('10000000-0000-4000-8000-000000000001', 'Apartment 18, Hazel Court', NULL, 'Clonee', 'Dublin', 'D15 A101'),
    ('10000000-0000-4000-8000-000000000002', '2 Cois Glaisín Close', 'Johnstown', 'Navan', 'Meath', 'C15 A102'),
    ('10000000-0000-4000-8000-000000000003', '8 Oak Avenue', NULL, 'Navan', 'Meath', 'C15 A103'),
    ('10000000-0000-4000-8000-000000000004', '12 Maple Drive', NULL, 'Clonee', 'Dublin', 'D15 A104'),
    ('10000000-0000-4000-8000-000000000005', '5 Willow Park', 'Johnstown', 'Navan', 'Meath', 'C15 A105'),
    ('10000000-0000-4000-8000-000000000006', '21 Riverbank Road', NULL, 'Trim', 'Meath', 'C15 A106'),
    ('10000000-0000-4000-8000-000000000007', '14 Meadow View', NULL, 'Trim', 'Meath', 'C15 A107'),
    ('10000000-0000-4000-8000-000000000008', '27 Harbour Terrace', NULL, 'Galway', 'Galway', 'H91 A108'),
    ('10000000-0000-4000-8000-000000000009', 'Apartment 6, Canal Wharf', 'Grand Canal Dock', 'Dublin', 'Dublin', 'D02 A109'),
    ('10000000-0000-4000-8000-000000000010', '3 Laurel Grove', NULL, 'Oranmore', 'Galway', 'H91 A110'),
    ('10000000-0000-4000-8000-000000000011', '41 Rathmore Road', 'Drumcondra', 'Dublin', 'Dublin', 'D09 A111'),
    ('10000000-0000-4000-8000-000000000012', '9 Millbrook Avenue', NULL, 'Trim', 'Meath', 'C15 A112'),
    ('10000000-0000-4000-8000-000000000013', 'Site at Ballinderry Road', NULL, 'Kells', 'Meath', 'A82 A113'),
    ('10000000-0000-4000-8000-000000000014', 'Apartment 22, Salthill Court', 'Salthill', 'Galway', 'Galway', 'H91 A114'),
    ('10000000-0000-4000-8000-000000000015', 'The Old Rectory', 'Church Lane', 'Swords', 'Dublin', 'K67 A115'),
    ('10000000-0000-4000-8000-000000000016', '16 Orchard View', NULL, 'Lucan', 'Dublin', 'K78 A116'),
    ('10000000-0000-4000-8000-000000000017', '7 Beech Lawn', NULL, 'Clonee', 'Dublin', 'D15 A117')
ON CONFLICT (id) DO NOTHING;

INSERT INTO users (id, identity_id, first_name, last_name, email, phone_number, address_id, is_verified)
VALUES
    ('20000000-0000-4000-8000-000000000001', :'michael_identity_id', 'Michael', 'Grinnell', 'michael.grinnell@example.com', '+353 1 555 0101', '10000000-0000-4000-8000-000000000003', true),
    ('20000000-0000-4000-8000-000000000002', 'aoife-byrne', 'Aoife', 'Byrne', 'aoife.byrne@example.com', '+353 1 555 0102', '10000000-0000-4000-8000-000000000004', false),
    ('20000000-0000-4000-8000-000000000003', 'patrick-and-cara', 'Patrick', 'and Cara', 'patrick.cara@example.com', '+353 1 555 0103', '10000000-0000-4000-8000-000000000017', true),
    ('20000000-0000-4000-8000-000000000004', 'ciaran-murphy', 'Ciarán', 'Murphy', 'ciaran.murphy@example.com', '+353 1 555 0104', '10000000-0000-4000-8000-000000000005', true),
    ('20000000-0000-4000-8000-000000000005', 'niamh-kelly', 'Niamh', 'Kelly', 'niamh.kelly@example.com', '+353 1 555 0105', '10000000-0000-4000-8000-000000000006', false)
ON CONFLICT (id) DO NOTHING;

INSERT INTO buyer_profiles (id, user_id, buyer_type, buying_position)
VALUES
    ('50000000-0000-4000-8000-000000000001', '20000000-0000-4000-8000-000000000001', 'moving_home', 'dependent_on_sale'),
    ('50000000-0000-4000-8000-000000000002', '20000000-0000-4000-8000-000000000002', 'first_time_buyer', 'approval_in_principle'),
    ('50000000-0000-4000-8000-000000000003', '20000000-0000-4000-8000-000000000004', 'investment', 'cash_buyer')
ON CONFLICT (id) DO NOTHING;

INSERT INTO properties (
    id, address_id, property_type, bedrooms, bathrooms, year_built,
    ber_rating, floor_area_sqm, description, created_at, updated_at)
VALUES
    (
        '30000000-0000-4000-8000-000000000001', '10000000-0000-4000-8000-000000000001',
        'apartment', 2, 2, 2014, 'B3', 68,
        'A well-kept two-bedroom apartment in Clonee, Dublin 15. Bright open-plan living area, modern kitchen, main bedroom with ensuite, and good transport links to Blanchardstown and Dublin city.',
        CURRENT_TIMESTAMP - INTERVAL '35 days', CURRENT_TIMESTAMP - INTERVAL '3 days'
    ),
    (
        '30000000-0000-4000-8000-000000000002', '10000000-0000-4000-8000-000000000002',
        'semi_detached', 4, 3, 2018, 'A3', 125,
        'A bright and well-maintained semi-detached home in Johnstown, Navan. Modern kitchen, generous living space, four bedrooms, and a rear garden. Close to schools, shops, and local services.',
        CURRENT_TIMESTAMP - INTERVAL '26 days', CURRENT_TIMESTAMP - INTERVAL '2 days'
    ),
    (
        '30000000-0000-4000-8000-000000000003', '10000000-0000-4000-8000-000000000007',
        'terraced', 3, 1, NULL, NULL, NULL, NULL,
        CURRENT_TIMESTAMP - INTERVAL '1 day', CURRENT_TIMESTAMP - INTERVAL '1 day'
    ),
    (
        '30000000-0000-4000-8000-000000000004', '10000000-0000-4000-8000-000000000008',
        'terraced', 3, 2, 1998, 'C1', 96,
        'A bright terraced home a short walk from Galway city centre. Three bedrooms, a renovated kitchen, and a south-facing yard.',
        CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '2 days'
    ),
    (
        '30000000-0000-4000-8000-000000000005', '10000000-0000-4000-8000-000000000009',
        'apartment', 1, 1, 2016, 'A3', 51,
        'A modern one-bedroom apartment beside Grand Canal Dock. Open-plan living area, private balcony, and secure bike storage.',
        CURRENT_TIMESTAMP - INTERVAL '4 days', CURRENT_TIMESTAMP - INTERVAL '4 days'
    ),
    (
        '30000000-0000-4000-8000-000000000006', '10000000-0000-4000-8000-000000000010',
        'detached', 5, 4, 2008, 'B2', 210,
        'A spacious five-bedroom family home on a quiet road in Oranmore. Large garden, home office, and good access to Galway city.',
        CURRENT_TIMESTAMP - INTERVAL '6 days', CURRENT_TIMESTAMP - INTERVAL '6 days'
    ),
    (
        '30000000-0000-4000-8000-000000000007', '10000000-0000-4000-8000-000000000011',
        'terraced', 2, 1, 1935, 'E1', 74,
        'A two-bedroom period terrace in Drumcondra with original fireplaces and a sunny rear garden. Close to parks, schools, and bus routes.',
        CURRENT_TIMESTAMP - INTERVAL '9 days', CURRENT_TIMESTAMP - INTERVAL '9 days'
    ),
    (
        '30000000-0000-4000-8000-000000000008', '10000000-0000-4000-8000-000000000012',
        'semi_detached', 3, 2, 2004, 'B3', 108,
        'A well-presented three-bedroom semi-detached home within walking distance of Trim town. Kitchen extension and off-street parking.',
        CURRENT_TIMESTAMP - INTERVAL '11 days', CURRENT_TIMESTAMP - INTERVAL '11 days'
    ),
    (
        '30000000-0000-4000-8000-000000000009', '10000000-0000-4000-8000-000000000013',
        'site', 0, 0, NULL, NULL, NULL,
        'A level half-acre site on the edge of Kells with road frontage and mains water nearby.',
        CURRENT_TIMESTAMP - INTERVAL '13 days', CURRENT_TIMESTAMP - INTERVAL '13 days'
    ),
    (
        '30000000-0000-4000-8000-000000000010', '10000000-0000-4000-8000-000000000014',
        'apartment', 2, 1, 2001, 'C3', 70,
        'A two-bedroom apartment in Salthill with sea views from the living room. Lift access and one parking space.',
        CURRENT_TIMESTAMP - INTERVAL '16 days', CURRENT_TIMESTAMP - INTERVAL '16 days'
    ),
    (
        '30000000-0000-4000-8000-000000000011', '10000000-0000-4000-8000-000000000015',
        'detached', 4, 3, 1880, 'Exempt', 240,
        'A restored period house on mature grounds near Swords. Four bedrooms, a library, and a walled garden.',
        CURRENT_TIMESTAMP - INTERVAL '19 days', CURRENT_TIMESTAMP - INTERVAL '19 days'
    ),
    (
        '30000000-0000-4000-8000-000000000012', '10000000-0000-4000-8000-000000000016',
        'semi_detached', 3, 3, 2020, 'A2', 115,
        'An energy-efficient three-bedroom home built in 2020. Heat pump, solar panels, and a landscaped rear garden.',
        CURRENT_TIMESTAMP - INTERVAL '24 days', CURRENT_TIMESTAMP - INTERVAL '24 days'
    )
ON CONFLICT (id) DO NOTHING;

INSERT INTO listings (id, property_id, seller_id, asking_price_euro, status, published_at, created_at, updated_at)
VALUES
    (
        '40000000-0000-4000-8000-000000000001', '30000000-0000-4000-8000-000000000001',
        '20000000-0000-4000-8000-000000000003', 325000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '30 days', CURRENT_TIMESTAMP - INTERVAL '30 days', CURRENT_TIMESTAMP - INTERVAL '3 days'
    ),
    (
        '40000000-0000-4000-8000-000000000002', '30000000-0000-4000-8000-000000000002',
        '20000000-0000-4000-8000-000000000001', 425000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '21 days', CURRENT_TIMESTAMP - INTERVAL '21 days', CURRENT_TIMESTAMP - INTERVAL '2 days'
    ),
    (
        '40000000-0000-4000-8000-000000000003', '30000000-0000-4000-8000-000000000003',
        '20000000-0000-4000-8000-000000000001', 295000, 'draft',
        NULL, CURRENT_TIMESTAMP - INTERVAL '1 day', CURRENT_TIMESTAMP - INTERVAL '1 day'
    ),
    (
        '40000000-0000-4000-8000-000000000004', '30000000-0000-4000-8000-000000000004',
        '20000000-0000-4000-8000-000000000003', 385000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '2 days', CURRENT_TIMESTAMP - INTERVAL '2 days'
    ),
    (
        '40000000-0000-4000-8000-000000000005', '30000000-0000-4000-8000-000000000005',
        '20000000-0000-4000-8000-000000000004', 395000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '4 days', CURRENT_TIMESTAMP - INTERVAL '4 days', CURRENT_TIMESTAMP - INTERVAL '4 days'
    ),
    (
        '40000000-0000-4000-8000-000000000006', '30000000-0000-4000-8000-000000000006',
        '20000000-0000-4000-8000-000000000004', 695000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '6 days', CURRENT_TIMESTAMP - INTERVAL '6 days', CURRENT_TIMESTAMP - INTERVAL '6 days'
    ),
    (
        '40000000-0000-4000-8000-000000000007', '30000000-0000-4000-8000-000000000007',
        '20000000-0000-4000-8000-000000000003', 450000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '9 days', CURRENT_TIMESTAMP - INTERVAL '9 days', CURRENT_TIMESTAMP - INTERVAL '9 days'
    ),
    (
        '40000000-0000-4000-8000-000000000008', '30000000-0000-4000-8000-000000000008',
        '20000000-0000-4000-8000-000000000004', 325000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '11 days', CURRENT_TIMESTAMP - INTERVAL '11 days', CURRENT_TIMESTAMP - INTERVAL '11 days'
    ),
    (
        '40000000-0000-4000-8000-000000000009', '30000000-0000-4000-8000-000000000009',
        '20000000-0000-4000-8000-000000000003', 95000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '13 days', CURRENT_TIMESTAMP - INTERVAL '13 days', CURRENT_TIMESTAMP - INTERVAL '13 days'
    ),
    (
        '40000000-0000-4000-8000-000000000010', '30000000-0000-4000-8000-000000000010',
        '20000000-0000-4000-8000-000000000003', 310000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '16 days', CURRENT_TIMESTAMP - INTERVAL '16 days', CURRENT_TIMESTAMP - INTERVAL '16 days'
    ),
    (
        '40000000-0000-4000-8000-000000000011', '30000000-0000-4000-8000-000000000011',
        '20000000-0000-4000-8000-000000000004', 1250000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '19 days', CURRENT_TIMESTAMP - INTERVAL '19 days', CURRENT_TIMESTAMP - INTERVAL '19 days'
    ),
    (
        '40000000-0000-4000-8000-000000000012', '30000000-0000-4000-8000-000000000012',
        '20000000-0000-4000-8000-000000000003', 515000, 'listed',
        CURRENT_TIMESTAMP - INTERVAL '24 days', CURRENT_TIMESTAMP - INTERVAL '24 days', CURRENT_TIMESTAMP - INTERVAL '24 days'
    )
ON CONFLICT (id) DO NOTHING;
